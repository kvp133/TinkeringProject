using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Infrastructure.Repositories
{
    public class StuCourseEnrollmentRepository : IBaseRepository<Stu_CourseEnrollment>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_CourseEnrollment> _enrollments;

        public StuCourseEnrollmentRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _enrollments = _dbContext.Set<Stu_CourseEnrollment>();
        }

        public IQueryable<Stu_CourseEnrollment> Query()
        {
            try
            {
                return _enrollments.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_CourseEnrollment.", ex);
            }
        }

        public async Task<List<Stu_CourseEnrollment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _enrollments.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_CourseEnrollment records.", ex);
            }
        }

        public async Task<List<Stu_CourseEnrollment>> FindAsync(Expression<Func<Stu_CourseEnrollment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _enrollments.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_CourseEnrollment records.", ex);
            }
        }

        public async Task<Stu_CourseEnrollment?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _enrollments.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_CourseEnrollment with id {id}.", ex);
            }
        }

        public async Task<Stu_CourseEnrollment> AddAsync(Stu_CourseEnrollment entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by UserId + CourseID combination before creating
                var exists = await _enrollments.AnyAsync(
                    x => x.UserId == entity.UserId && x.CourseID == entity.CourseID, 
                    cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Enrollment already exists for UserId '{entity.UserId}' and CourseID {entity.CourseID}.");
                }

                await _enrollments.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseEnrollment due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseEnrollment.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_CourseEnrollment> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var enrollments = entities.ToList();
                var duplicateInput = enrollments
                    .GroupBy(e => new { e.UserId, e.CourseID })
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate enrollment found in input: UserId '{duplicateInput.UserId}', CourseID {duplicateInput.CourseID}.");
                }

                var existingEnrollments = await _enrollments
                    .Where(x => enrollments.Any(e => e.UserId == x.UserId && e.CourseID == x.CourseID))
                    .Select(x => new { x.UserId, x.CourseID })
                    .ToListAsync(cancellationToken);
                if (existingEnrollments.Any())
                {
                    var first = existingEnrollments.First();
                    throw new InvalidOperationException($"Enrollment already exists: UserId '{first.UserId}', CourseID {first.CourseID}");
                }

                await _enrollments.AddRangeAsync(enrollments, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseEnrollment range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseEnrollment range.", ex);
            }
        }

        public async Task<Stu_CourseEnrollment> UpdateAsync(Stu_CourseEnrollment entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _enrollments.AsNoTracking().FirstOrDefaultAsync(x => x.EnrollmentId == entity.EnrollmentId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Stu_CourseEnrollment with id {entity.EnrollmentId} was not found.");
                }

                // Prevent duplicate UserId + CourseID combination on other records
                var duplicateExists = await _enrollments.AnyAsync(
                    x => x.UserId == entity.UserId && x.CourseID == entity.CourseID && x.EnrollmentId != entity.EnrollmentId, 
                    cancellationToken);
                if (duplicateExists)
                {
                    throw new InvalidOperationException($"Enrollment already exists for UserId '{entity.UserId}' and CourseID {entity.CourseID}.");
                }

                _enrollments.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseEnrollment due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseEnrollment.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_CourseEnrollment> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var enrollments = entities.ToList();
                var ids = enrollments.Select(e => e.EnrollmentId).ToList();

                var duplicateInput = enrollments
                    .GroupBy(e => new { e.UserId, e.CourseID })
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate enrollment found in input: UserId '{duplicateInput.UserId}', CourseID {duplicateInput.CourseID}.");
                }

                // Check existence for all ids
                var existingIds = await _enrollments.Where(x => ids.Contains(x.EnrollmentId)).Select(x => x.EnrollmentId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Stu_CourseEnrollment id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate UserId + CourseID combinations with others
                var duplicateCombinations = await _enrollments
                    .Where(x => enrollments.Any(e => e.UserId == x.UserId && e.CourseID == x.CourseID && !ids.Contains(x.EnrollmentId)))
                    .Select(x => new { x.UserId, x.CourseID })
                    .ToListAsync(cancellationToken);
                if (duplicateCombinations.Any())
                {
                    var first = duplicateCombinations.First();
                    throw new InvalidOperationException($"Enrollment already exists: UserId '{first.UserId}', CourseID {first.CourseID}");
                }

                _enrollments.UpdateRange(enrollments);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseEnrollment range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseEnrollment range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_CourseEnrollment entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _enrollments.FirstOrDefaultAsync(x => x.EnrollmentId == entity.EnrollmentId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Stu_CourseEnrollment with id {entity.EnrollmentId} was not found.");
                }
                _enrollments.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseEnrollment due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseEnrollment.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_CourseEnrollment> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.EnrollmentId).ToList();
                var existing = await _enrollments.Where(x => ids.Contains(x.EnrollmentId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.EnrollmentId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Stu_CourseEnrollment id(s) not found: {string.Join(", ", missingIds)}");
                }
                _enrollments.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseEnrollment range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseEnrollment range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_CourseEnrollment, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _enrollments.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_CourseEnrollment.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_CourseEnrollment, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _enrollments.CountAsync(cancellationToken)
                    : await _enrollments.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_CourseEnrollment records.", ex);
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_CourseEnrollment due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_CourseEnrollment.", ex);
            }
        }

        public async Task<PagedResult<Stu_CourseEnrollment>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_CourseEnrollment, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _enrollments.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => 
                        x.UserId.Contains(request.SearchTerm) ||
                        x.CourseID.ToString().Contains(request.SearchTerm));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "enrollmentid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.EnrollmentId)
                                : query.OrderBy(x => x.EnrollmentId);
                            break;
                        case "userid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.UserId)
                                : query.OrderBy(x => x.UserId);
                            break;
                        case "courseid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CourseID)
                                : query.OrderBy(x => x.CourseID);
                            break;
                        case "isfavorite":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.IsFavorite)
                                : query.OrderBy(x => x.IsFavorite);
                            break;
                        case "createdtime":
                        case "createddtime":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        case "flagactive":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.FlagActive)
                                : query.OrderBy(x => x.FlagActive);
                            break;
                        default:
                            query = query.OrderByDescending(x => x.CreateDTime);
                            break;
                    }
                }
                else
                {
                    query = query.OrderByDescending(x => x.CreateDTime);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_CourseEnrollment>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_CourseEnrollment records.", ex);
            }
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.RollbackTransactionAsync(cancellationToken);
        }
    }
}
