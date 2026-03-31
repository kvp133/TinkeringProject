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
    public class MstLessonRepository : IBaseRepository<Mst_Lesson>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Lesson> _lessons;

        public MstLessonRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _lessons = _dbContext.Set<Mst_Lesson>();
        }

        public IQueryable<Mst_Lesson> Query()
        {
            try
            {
                return _lessons.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_Lesson.", ex);
            }
        }

        public async Task<List<Mst_Lesson>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessons.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_Lesson records.", ex);
            }
        }

        public async Task<List<Mst_Lesson>> FindAsync(Expression<Func<Mst_Lesson, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessons.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Lesson records.", ex);
            }
        }

        public async Task<Mst_Lesson?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessons.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Lesson with id {id}.", ex);
            }
        }

        public async Task<Mst_Lesson> AddAsync(Mst_Lesson entity, CancellationToken cancellationToken = default)
        {
            try
            {
                //// Check duplicate by LevelName before creating
                //var exists = await _lessons.AnyAsync(x => x.LessonTitle == entity.LessonTitle, cancellationToken);
                //if (exists)
                //{
                //    throw new InvalidOperationException($"Lesson with name '{entity.LessonTitle}' already exists.");
                //}

                await _lessons.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Lesson due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Lesson.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_Lesson> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.LessonTitle).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate Lesson Title '{duplicateInput}' found in input.");
                }

                var existingNames = await _lessons.Where(x => names.Contains(x.LessonTitle))
                    .Select(x => x.LessonTitle)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"Lesson Title(s) already exist: {string.Join(", ", existingNames)}");
                }

                await _lessons.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Lesson range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Lesson range.", ex);
            }
        }

        public async Task<Mst_Lesson> UpdateAsync(Mst_Lesson entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _lessons.AsNoTracking().FirstOrDefaultAsync(x => x.LessonID == entity.LessonID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_Lesson with id {entity.LessonID} was not found.");
                }

                //// Prevent duplicate name on other records
                //var nameTaken = await _lessons.AnyAsync(x => x.LessonTitle == entity.LessonTitle && x.LessonID != entity.LessonID, cancellationToken);
                //if (nameTaken)
                //{
                //    throw new InvalidOperationException($"Lesson with title '{entity.LessonTitle}' already exists.");
                //}

                _lessons.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Lesson due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Lesson.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_Lesson> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonID).ToList();
                var names = entities.Select(e => e.LessonTitle).ToList();

                var duplicateInputName = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate Lesson Title '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _lessons.Where(x => ids.Contains(x.LessonID)).Select(x => x.LessonID).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Lesson id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _lessons
                    .Where(x => names.Contains(x.LessonTitle) && !ids.Contains(x.LessonID))
                    .Select(x => x.LessonTitle)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"Lesson Title(s) already exist: {string.Join(", ", takenNames)}");
                }

                _lessons.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Lesson range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Lesson range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_Lesson entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _lessons.FirstOrDefaultAsync(x => x.LessonID == entity.LessonID, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_Lesson with id {entity.LessonID} was not found.");
                }
                _lessons.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Lesson due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Lesson.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_Lesson> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonID).ToList();
                var existing = await _lessons.Where(x => ids.Contains(x.LessonID)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.LessonID)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Lesson id(s) not found: {string.Join(", ", missingIds)}");
                }
                _lessons.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Lesson range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Lesson range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Lesson, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessons.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Lesson.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Lesson, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _lessons.CountAsync(cancellationToken)
                    : await _lessons.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Lesson records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Mst_Lesson due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_Lesson.", ex);
            }
        }

        public async Task<PagedResult<Mst_Lesson>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_Lesson, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _lessons.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.LessonTitle.Contains(request.SearchTerm));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "levelname":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.LessonTitle)
                                : query.OrderBy(x => x.LessonTitle);
                            break;
                        case "orderidx":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.OrderIdx)
                                : query.OrderBy(x => x.OrderIdx);
                            break;
                        case "createdtime":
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
                            query = query.OrderBy(x => x.LessonID);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LessonID);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Mst_Lesson>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_Lesson records.", ex);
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
