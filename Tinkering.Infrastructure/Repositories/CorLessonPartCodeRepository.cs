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
    public class CorLessonPartCodeRepository : IBaseRepository<Cor_LessonPartCode>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartCode> _codes;

        public CorLessonPartCodeRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _codes = _dbContext.Set<Cor_LessonPartCode>();
        }

        public IQueryable<Cor_LessonPartCode> Query()
        {
            try
            {
                return _codes.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartCode.", ex);
            }
        }

        public async Task<List<Cor_LessonPartCode>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codes.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartCode records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartCode>> FindAsync(Expression<Func<Cor_LessonPartCode, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codes.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartCode records.", ex);
            }
        }

        public async Task<Cor_LessonPartCode?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id is ValueTuple<long, string> tuple)
                {
                    return await _codes.FirstOrDefaultAsync(x => x.LessonPartCodeId == tuple.Item1 && x.LanguageCode == tuple.Item2, cancellationToken);
                }
                throw new ArgumentException("Expected id as (long lessonPartCodeId, string language) tuple.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve Cor_LessonPartCode with composite id.", ex);
            }
        }

        public async Task<Cor_LessonPartCode> AddAsync(Cor_LessonPartCode entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = await _codes.AnyAsync(x => x.LessonPartId == entity.LessonPartId && x.LanguageCode == entity.LanguageCode, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Code definition already exists for language '{entity.LanguageCode}' on this lesson part.");
                }

                await _codes.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCode due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCode.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartCode> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var pairs = entities.Select(e => new { e.LessonPartId, e.LanguageCode }).ToList();
                var duplicateInput = pairs
                    .GroupBy(p => new { p.LessonPartId, p.LanguageCode })
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate Code entries in input for LessonPartId={duplicateInput.LessonPartId}, Language={duplicateInput.LanguageCode}.");
                }

                var lessonIds = pairs.Select(p => p.LessonPartId).Distinct().ToList();
                var langs = pairs.Select(p => p.LanguageCode).Distinct().ToList();
                var existing = await _codes
                    .Where(x => lessonIds.Contains(x.LessonPartId) && langs.Contains(x.LanguageCode))
                    .Select(x => new { x.LessonPartId, x.LanguageCode })
                    .ToListAsync(cancellationToken);
                var taken = existing.Select(x => new { x.LessonPartId, x.LanguageCode }).Intersect(pairs).ToList();
                if (taken.Any())
                {
                    var list = string.Join(", ", taken.Select(t => $"(LessonPartId={t.LessonPartId}, Lang={t.LanguageCode})"));
                    throw new InvalidOperationException($"Code entries already exist: {list}");
                }

                await _codes.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCode range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCode range.", ex);
            }
        }

        public async Task<Cor_LessonPartCode> UpdateAsync(Cor_LessonPartCode entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _codes.AsNoTracking().FirstOrDefaultAsync(x => x.LessonPartCodeId == entity.LessonPartCodeId && x.LanguageCode == entity.LanguageCode, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartCode with id ({entity.LessonPartCodeId}, {entity.LanguageCode}) was not found.");
                }

                var conflict = await _codes.AnyAsync(x => x.LessonPartId == entity.LessonPartId && x.LanguageCode == entity.LanguageCode && !(x.LessonPartCodeId == entity.LessonPartCodeId && x.LanguageCode == entity.LanguageCode), cancellationToken);
                if (conflict)
                {
                    throw new InvalidOperationException($"Another code entry for language '{entity.LanguageCode}' already exists on this lesson part.");
                }

                _codes.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCode due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCode.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartCode> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => (e.LessonPartCodeId, e.LanguageCode)).ToList();
                var pairs = entities.Select(e => new { e.LessonPartId, e.LanguageCode, e.LessonPartCodeId }).ToList();

                var idKeys = ids.Select(t => $"{t.LessonPartCodeId}|{t.LanguageCode}").ToList();
                var existingIdAnon = await _codes
                    .Where(x => idKeys.Contains(x.LessonPartCodeId + "|" + x.LanguageCode)) 
                    .Select(x => new { x.LessonPartCodeId, x.LanguageCode })
                    .ToListAsync(cancellationToken);
                var existingIds = existingIdAnon.Select(x => (x.LessonPartCodeId, x.LanguageCode)).ToList();
                var missing = ids.Except(existingIds).ToList();
                if (missing.Any())
                {
                    var list = string.Join(", ", missing.Select(m => $"({m.LessonPartCodeId}, {m.LanguageCode})"));
                    throw new KeyNotFoundException($"Cor_LessonPartCode id(s) not found: {list}");
                }

                var takenPairs = await _codes
                    .Where(x => pairs.Select(p => p.LanguageCode).Contains(x.LanguageCode) && pairs.Select(p => p.LessonPartId).Contains(x.LessonPartId))
                    .Select(x => new { x.LessonPartId, x.LanguageCode, x.LessonPartCodeId })
                    .ToListAsync(cancellationToken);
                var conflicts = takenPairs
                    .Where(t => pairs.Any(p => p.LessonPartId == t.LessonPartId && p.LanguageCode == t.LanguageCode && p.LessonPartCodeId != t.LessonPartCodeId))
                    .ToList();
                if (conflicts.Any())
                {
                    var list = string.Join(", ", conflicts.Select(t => $"(LessonPartId={t.LessonPartId}, Lang={t.LanguageCode})"));
                    throw new InvalidOperationException($"Code language conflicts for: {list}");
                }

                _codes.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCode range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCode range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartCode entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _codes.FirstOrDefaultAsync(x => x.LessonPartCodeId == entity.LessonPartCodeId && x.LanguageCode == entity.LanguageCode, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartCode with id ({entity.LessonPartCodeId}, {entity.LanguageCode}) was not found.");
                }
                _codes.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCode due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCode.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartCode> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var entityList = entities.ToList();
                if (!entityList.Any())
                {
                    return;
                }

                var ids = entityList.Select(e => (e.LessonPartCodeId, e.LanguageCode)).ToList();
                
                // Use raw SQL for bulk delete to avoid EF Core generating individual DELETE statements
                // This is much more efficient for large datasets
                // Smaller batch size to avoid timeout and reduce lock time
                // Also reduce batch size further due to cascade delete overhead
                const int sqlBatchSize = 100;
                
                if (ids.Count > sqlBatchSize)
                {
                    // Process in smaller batches to avoid timeout and reduce lock time
                    for (int i = 0; i < ids.Count; i += sqlBatchSize)
                    {
                        var batchIds = ids.Skip(i).Take(sqlBatchSize).ToList();
                        await DeleteBatchAsync(batchIds, cancellationToken);
                    }
                }
                else
                {
                    await DeleteBatchAsync(ids, cancellationToken);
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCode range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCode range.", ex);
            }
        }

        private async Task DeleteBatchAsync(List<(long LessonPartCodeId, string LanguageCode)> ids, CancellationToken cancellationToken)
        {
            // Use PostgreSQL array with unnest for efficient bulk delete
            // This is more efficient than VALUES clause for smaller batches
            if (ids.Count == 0)
            {
                return;
            }

            // Build parameterized SQL query using arrays with proper tuple matching
            var codeIds = ids.Select(id => id.LessonPartCodeId).ToArray();
            var languageCodes = ids.Select(id => id.LanguageCode).ToArray();
            
            // Use array parameters with unnest - ensure arrays are matched by position
            var sql = @"
                DELETE FROM ""Cor_LessonPartCode""
                WHERE (""LessonPartCodeId"", ""LanguageCode"") IN (
                    SELECT * FROM unnest(@codeIds::bigint[], @languageCodes::text[]) AS t(""LessonPartCodeId"", ""LanguageCode"")
                )";
            
            var parameters = new[]
            {
                new NpgsqlParameter("@codeIds", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Bigint) { Value = codeIds },
                new NpgsqlParameter("@languageCodes", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Text) { Value = languageCodes }
            };
            
            // Use ExecuteSqlRawAsync with parameters array
            await _dbContext.Database.ExecuteSqlRawAsync(sql, parameters, cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartCode, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codes.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartCode.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartCode, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _codes.CountAsync(cancellationToken)
                    : await _codes.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartCode records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartCode due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartCode.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartCode>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartCode, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _codes.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.LanguageCode.Contains(request.SearchTerm) || x.Description.Contains(request.SearchTerm));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "language":
                            query = request.SortDescending ? query.OrderByDescending(x => x.LanguageCode) : query.OrderBy(x => x.LanguageCode);
                            break;
                        case "createdtime":
                            query = request.SortDescending ? query.OrderByDescending(x => x.CreateDTime) : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.LessonPartCodeId);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LessonPartCodeId);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query.Skip(skip).Take(request.PageSize).ToListAsync(cancellationToken);

                return new PagedResult<Cor_LessonPartCode>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartCode records.", ex);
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


