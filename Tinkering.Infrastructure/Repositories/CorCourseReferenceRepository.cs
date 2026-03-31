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
    public class CorCourseReferenceRepository : IBaseRepository<Cor_CourseReference>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_CourseReference> _corCourseReference;

        public CorCourseReferenceRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _corCourseReference = _dbContext.Set<Cor_CourseReference>();
        }

        public IQueryable<Cor_CourseReference> Query()
        {
            try
            {
                return _corCourseReference.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_CourseReference.", ex);
            }
        }

        public async Task<List<Cor_CourseReference>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _corCourseReference
                    .Include(x => x.Course)
                    .Include(x => x.File)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_CourseReference records.", ex);
            }
        }

        public async Task<List<Cor_CourseReference>> FindAsync(Expression<Func<Cor_CourseReference, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _corCourseReference
                    .Include(x => x.Course)
                    .Include(x => x.File)
                    .Where(predicate)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_CourseReference records.", ex);
            }
        }

        public async Task<Cor_CourseReference?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id is long longId)
                {
                    return await _corCourseReference
                        .Include(x => x.Course)
                        .Include(x => x.File)
                        .FirstOrDefaultAsync(x => x.ReferenceID == longId, cancellationToken);
                }
                else if (long.TryParse(id?.ToString(), out long parsedId))
                {
                    return await _corCourseReference
                        .Include(x => x.Course)
                        .Include(x => x.File)
                        .FirstOrDefaultAsync(x => x.ReferenceID == parsedId, cancellationToken);
                }
                else
                {
                    throw new ArgumentException($"Invalid id type: {id?.GetType()}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_CourseReference with id {id}.", ex);
            }
        }

        public async Task<Cor_CourseReference> AddAsync(Cor_CourseReference entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _corCourseReference.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_CourseReference due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_CourseReference.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_CourseReference> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _corCourseReference.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_CourseReference range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_CourseReference range.", ex);
            }
        }

        public async Task<Cor_CourseReference> UpdateAsync(Cor_CourseReference entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _corCourseReference.FirstOrDefaultAsync(x => x.ReferenceID == entity.ReferenceID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_CourseReference with id {entity.ReferenceID} was not found.");
                }
                _corCourseReference.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_CourseReference due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_CourseReference.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_CourseReference> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _corCourseReference.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_CourseReference range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_CourseReference range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_CourseReference entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _corCourseReference.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_CourseReference due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_CourseReference.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_CourseReference> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _corCourseReference.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_CourseReference range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_CourseReference range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_CourseReference, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _corCourseReference.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_CourseReference.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_CourseReference, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _corCourseReference.CountAsync(cancellationToken)
                    : await _corCourseReference.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_CourseReference records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_CourseReference due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_CourseReference.", ex);
            }
        }

        public async Task<PagedResult<Cor_CourseReference>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_CourseReference, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _corCourseReference.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.Title.Contains(request.SearchTerm) || 
                                           (x.Description != null && x.Description.Contains(request.SearchTerm)));
                }

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "title":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.Title)
                                : query.OrderBy(x => x.Title);
                            break;
                        case "orderidx":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.OrderIdx)
                                : query.OrderBy(x => x.OrderIdx);
                            break;
                        case "createtime":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.OrderIdx);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.OrderIdx);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .Include(x => x.Course)
                    .Include(x => x.File)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Cor_CourseReference>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_CourseReference records.", ex);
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

