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
    public class MstLanguageRepository : IBaseRepository<Mst_Language>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Language> _languages;

        public MstLanguageRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _languages = _dbContext.Set<Mst_Language>();
        }

        public IQueryable<Mst_Language> Query()
        {
            try
            {
                return _languages.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_Language.", ex);
            }
        }

        public async Task<List<Mst_Language>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _languages.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_Language records.", ex);
            }
        }

        public async Task<List<Mst_Language>> FindAsync(Expression<Func<Mst_Language, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _languages.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Language records.", ex);
            }
        }

        public async Task<Mst_Language?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _languages.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Language with id {id}.", ex);
            }
        }

        public async Task<Mst_Language> AddAsync(Mst_Language entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by LevelName before creating
                var exists = await _languages.AnyAsync(x => x.Name == entity.Name, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Language with name '{entity.Name}' already exists.");
                }

                await _languages.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Language due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Language.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_Language> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.Name).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate Language Name '{duplicateInput}' found in input.");
                }

                var existingNames = await _languages.Where(x => names.Contains(x.Name))
                    .Select(x => x.Name)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"Language Name(s) already exist: {string.Join(", ", existingNames)}");
                }

                await _languages.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Language range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Language range.", ex);
            }
        }

        public async Task<Mst_Language> UpdateAsync(Mst_Language entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _languages.AsNoTracking().FirstOrDefaultAsync(x => x.LanguageCode == entity.LanguageCode, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_Language with id {entity.LanguageCode} was not found.");
                }

                // Prevent duplicate name on other records
                var nameTaken = await _languages.AnyAsync(x => x.Name == entity.Name && x.LanguageCode != entity.LanguageCode, cancellationToken);
                if (nameTaken)
                {
                    throw new InvalidOperationException($"Language with name '{entity.Name}' already exists.");
                }

                _languages.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Language due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Language.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_Language> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LanguageCode).ToList();
                var names = entities.Select(e => e.Name).ToList();

                var duplicateInputName = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate Language Name '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _languages.Where(x => ids.Contains(x.LanguageCode)).Select(x => x.LanguageCode).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Language id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _languages
                    .Where(x => names.Contains(x.Name) && !ids.Contains(x.LanguageCode))
                    .Select(x => x.Name)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"Language Name(s) already exist: {string.Join(", ", takenNames)}");
                }

                _languages.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Language range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Language range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_Language entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _languages.FirstOrDefaultAsync(x => x.LanguageCode == entity.LanguageCode, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_Language with id {entity.LanguageCode} was not found.");
                }
                _languages.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Language due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Language.", ex);
            }   
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_Language> entities, CancellationToken cancellationToken = default)
        {   
            try
            {
                var ids = entities.Select(e => e.LanguageCode).ToList();
                var existing = await _languages.Where(x => ids.Contains(x.LanguageCode)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.LanguageCode)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Language id(s) not found: {string.Join(", ", missingIds)}");
                }
                _languages.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Language range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Language range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Language, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _languages.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Language.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Language, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _languages.CountAsync(cancellationToken)
                    : await _languages.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Language records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Mst_Language due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_Language.", ex);
            }
        }

        public async Task<PagedResult<Mst_Language>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_Language, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _languages.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.Name.Contains(request.SearchTerm));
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
                                ? query.OrderByDescending(x => x.Name)
                                : query.OrderBy(x => x.Name);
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
                            query = query.OrderBy(x => x.LanguageCode);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LanguageCode);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Mst_Language>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_Language records.", ex);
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
