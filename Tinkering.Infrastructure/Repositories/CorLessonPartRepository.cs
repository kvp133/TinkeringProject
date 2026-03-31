using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Npgsql;

namespace Tinkering.Infrastructure.Repositories
{
    public class CorLessonPartRepository : IBaseRepository<Cor_LessonPart>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPart> _lessonParts;

        public CorLessonPartRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _lessonParts = _dbContext.Set<Cor_LessonPart>();
        }

        public IQueryable<Cor_LessonPart> Query()
        {
            try
            {
                return _lessonParts.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPart.", ex);
            }
        }

        public async Task<List<Cor_LessonPart>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonParts.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPart records.", ex);
            }
        }

        public async Task<List<Cor_LessonPart>> FindAsync(Expression<Func<Cor_LessonPart, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonParts.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPart records.", ex);
            }
        }

        public async Task<Cor_LessonPart?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonParts.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPart with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPart> AddAsync(Cor_LessonPart entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // All types (Quiz, Code, Video, Theory) now allow multiple LessonParts per Lesson
                // No need to check for duplicates with existing records

                await _lessonParts.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPart due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPart.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPart> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var entityList = entities.ToList();
                
                // All types (Quiz, Code, Video, Theory) now allow multiple LessonParts per Lesson
                // No validation needed - users can create multiple LessonParts of the same type for the same Lesson

                await _lessonParts.AddRangeAsync(entityList, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPart range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPart range.", ex);
            }
        }

        public async Task<Cor_LessonPart> UpdateAsync(Cor_LessonPart entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _lessonParts.AsNoTracking().FirstOrDefaultAsync(x => x.LessonPartId == entity.LessonPartId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPart with id {entity.LessonPartId} was not found.");
                }

                // All types (Quiz, Code, Video, Theory) now allow multiple LessonParts per Lesson
                // No need to check for conflicts with other records

                _lessonParts.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPart due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPart.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPart> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var entityList = entities.ToList();
                var ids = entityList.Select(e => e.LessonPartId).ToList();
                
                // Check for duplicates in input
                // All types (Quiz, Code, Video, Theory) now allow multiple LessonParts per Lesson
                // No validation needed - users can create multiple LessonParts of the same type for the same Lesson

                var existingIds = await _lessonParts.Where(x => ids.Contains(x.LessonPartId)).Select(x => x.LessonPartId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPart id(s) not found: {string.Join(", ", missingIds)}");
                }

                // No need to check conflicts with existing records since all types allow multiple LessonParts

                _lessonParts.UpdateRange(entityList);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPart range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPart range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPart entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _lessonParts.FirstOrDefaultAsync(x => x.LessonPartId == entity.LessonPartId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPart with id {entity.LessonPartId} was not found.");
                }
                _lessonParts.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPart due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPart.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPart> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var entityList = entities.ToList();
                if (!entityList.Any())
                {
                    return;
                }

                var ids = entityList.Select(e => e.LessonPartId).ToList();
                
                // Use raw SQL for bulk delete to leverage PostgreSQL's optimized cascade delete
                // This is more efficient than EF Core RemoveRange, especially when there are many child entities
                // PostgreSQL will handle cascade delete internally and more efficiently
                const int sqlBatchSize = 500;
                
                if (ids.Count > sqlBatchSize)
                {
                    // Process in batches to avoid SQL parameter limits
                    for (int i = 0; i < ids.Count; i += sqlBatchSize)
                    {
                        var batchIds = ids.Skip(i).Take(sqlBatchSize).ToArray();
                        await DeleteBatchAsync(batchIds, cancellationToken);
                    }
                }
                else
                {
                    await DeleteBatchAsync(ids.ToArray(), cancellationToken);
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPart range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPart range.", ex);
            }
        }

        private async Task DeleteBatchAsync(long[] ids, CancellationToken cancellationToken)
        {
            if (ids.Length == 0)
            {
                return;
            }

            // Use PostgreSQL array with unnest for efficient bulk delete
            // PostgreSQL will automatically handle cascade delete for all child entities:
            // - Cor_LessonPartCode → Cor_LessonPartCodeTestCase
            // - Cor_LessonPartQuiz → Cor_LessonPartQuizOption
            // - Cor_LessonPartVideo
            // - Cor_LessonPartTheory
            var sql = @"
                DELETE FROM ""Cor_LessonPart""
                WHERE ""LessonPartId"" = ANY(@ids::bigint[])";
            
            var parameters = new[]
            {
                new NpgsqlParameter("@ids", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Bigint) { Value = ids }
            };
            
            await _dbContext.Database.ExecuteSqlRawAsync(sql, parameters, cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPart, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonParts.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPart.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPart, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _lessonParts.CountAsync(cancellationToken)
                    : await _lessonParts.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPart records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPart due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPart.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPart>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPart, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _lessonParts.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    // No textual field to search reliably; fallback to LessonId string contains
                    if (long.TryParse(request.SearchTerm, out var lessonId))
                    {
                        query = query.Where(x => x.LessonId == lessonId);
                    }
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "type":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.Type)
                                : query.OrderBy(x => x.Type);
                            break;
                        case "status":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.Status)
                                : query.OrderBy(x => x.Status);
                            break;
                        case "durationseconds":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.DurationSeconds)
                                : query.OrderBy(x => x.DurationSeconds);
                            break;
                        case "createdtime":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.LessonPartId);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LessonPartId);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Cor_LessonPart>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPart records.", ex);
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


