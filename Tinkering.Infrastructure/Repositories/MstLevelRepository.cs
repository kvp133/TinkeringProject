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
    public class MstLevelRepository : IBaseRepository<Mst_Level>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Level> _levels;

        public MstLevelRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _levels = _dbContext.Set<Mst_Level>();
        }

        public IQueryable<Mst_Level> Query()
        {
            try
            {
                return _levels.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_Level.", ex);
            }
        }

        public async Task<List<Mst_Level>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _levels.OrderBy(x => x.OrderIdx).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_Level records.", ex);
            }
        }

        public async Task<List<Mst_Level>> FindAsync(Expression<Func<Mst_Level, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _levels.Where(predicate).OrderBy(x => x.OrderIdx).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Level records.", ex);
            }
        }

        public async Task<Mst_Level?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _levels.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Level with id {id}.", ex);
            }
        }

        public async Task<Mst_Level> AddAsync(Mst_Level entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by LevelName before creating
                var exists = await _levels.AnyAsync(x => x.LevelName == entity.LevelName, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Level with name '{entity.LevelName}' already exists.");
                }

                await _levels.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Level due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Level.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_Level> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.LevelName).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate LevelName '{duplicateInput}' found in input.");
                }

                var existingNames = await _levels.Where(x => names.Contains(x.LevelName))
                    .Select(x => x.LevelName)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"LevelName(s) already exist: {string.Join(", ", existingNames)}");
                }

                await _levels.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Level range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Level range.", ex);
            }
        }

        public async Task<Mst_Level> UpdateAsync(Mst_Level entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _levels.AsNoTracking().FirstOrDefaultAsync(x => x.LevelID == entity.LevelID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_Level with id {entity.LevelID} was not found.");
                }

                // Prevent duplicate name on other records
                var nameTaken = await _levels.AnyAsync(x => x.LevelName == entity.LevelName && x.LevelID != entity.LevelID, cancellationToken);
                if (nameTaken)
                {
                    throw new InvalidOperationException($"Level with name '{entity.LevelName}' already exists.");
                }

                _levels.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Level due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Level.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_Level> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LevelID).ToList();
                var names = entities.Select(e => e.LevelName).ToList();

                var duplicateInputName = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate LevelName '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _levels.Where(x => ids.Contains(x.LevelID)).Select(x => x.LevelID).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Level id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _levels
                    .Where(x => names.Contains(x.LevelName) && !ids.Contains(x.LevelID))
                    .Select(x => x.LevelName)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"LevelName(s) already exist: {string.Join(", ", takenNames)}");
                }

                _levels.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Level range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Level range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_Level entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _levels.FirstOrDefaultAsync(x => x.LevelID == entity.LevelID, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_Level with id {entity.LevelID} was not found.");
                }
                _levels.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_Level> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LevelID).ToList();
                var existing = await _levels.Where(x => ids.Contains(x.LevelID)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.LevelID)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Level id(s) not found: {string.Join(", ", missingIds)}");
                }
                _levels.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Level, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _levels.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Level.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Level, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _levels.CountAsync(cancellationToken)
                    : await _levels.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Level records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Mst_Level due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_Level.", ex);
            }
        }

        public async Task<PagedResult<Mst_Level>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_Level, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _levels.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.LevelName.Contains(request.SearchTerm));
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
                                ? query.OrderByDescending(x => x.LevelName)
                                : query.OrderBy(x => x.LevelName);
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
                            query = query.OrderBy(x => x.OrderIdx);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.OrderIdx);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Mst_Level>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_Level records.", ex);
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
