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
    public class MstCategoryRepository : IBaseRepository<Mst_Category>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Category> _categories;

        public MstCategoryRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _categories = _dbContext.Set<Mst_Category>();
        }

        public IQueryable<Mst_Category> Query()
        {
            try
            {
                return _categories.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_Category.", ex);
            }
        }

        public async Task<List<Mst_Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _categories.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_Category records.", ex);
            }
        }

        public async Task<List<Mst_Category>> FindAsync(Expression<Func<Mst_Category, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _categories.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Category records.", ex);
            }
        }

        public async Task<Mst_Category?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _categories.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Category with id {id}.", ex);
            }
        }

        public async Task<Mst_Category> AddAsync(Mst_Category entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by CategoryName before creating
                var exists = await _categories.AnyAsync(x => x.CategoryName == entity.CategoryName, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Category with name '{entity.CategoryName}' already exists.");
                }

                await _categories.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Category due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Category.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_Category> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.CategoryName).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate CategoryName '{duplicateInput}' found in input.");
                }

                var existingNames = await _categories.Where(x => names.Contains(x.CategoryName))
                    .Select(x => x.CategoryName)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"CategoryName(s) already exist: {string.Join(", ", existingNames)}");
                }

                await _categories.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Category range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Category range.", ex);
            }
        }

        public async Task<Mst_Category> UpdateAsync(Mst_Category entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _categories.AsNoTracking().FirstOrDefaultAsync(x => x.CategoryID == entity.CategoryID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_Category with id {entity.CategoryID} was not found.");
                }

                // Prevent duplicate name on other records
                var nameTaken = await _categories.AnyAsync(x => x.CategoryName == entity.CategoryName && x.CategoryID != entity.CategoryID, cancellationToken);
                if (nameTaken)
                {
                    throw new InvalidOperationException($"Category with name '{entity.CategoryName}' already exists.");
                }

                _categories.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Category due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Category.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_Category> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.CategoryID).ToList();
                var names = entities.Select(e => e.CategoryName).ToList();

                var duplicateInputName = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate CategoryName '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _categories.Where(x => ids.Contains(x.CategoryID)).Select(x => x.CategoryID).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Category id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _categories
                    .Where(x => names.Contains(x.CategoryName) && !ids.Contains(x.CategoryID))
                    .Select(x => x.CategoryName)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"CategoryName(s) already exist: {string.Join(", ", takenNames)}");
                }

                _categories.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Category range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Category range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_Category entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _categories.FirstOrDefaultAsync(x => x.CategoryID == entity.CategoryID, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_Category with id {entity.CategoryID} was not found.");
                }
                _categories.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Category due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Category.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_Category> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.CategoryID).ToList();
                var existing = await _categories.Where(x => ids.Contains(x.CategoryID)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.CategoryID)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Category id(s) not found: {string.Join(", ", missingIds)}");
                }
                _categories.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Category range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Category range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Category, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _categories.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Category.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Category, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _categories.CountAsync(cancellationToken)
                    : await _categories.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Category records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Mst_Category due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_Category.", ex);
            }
        }

        public async Task<PagedResult<Mst_Category>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_Category, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _categories.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.CategoryName.Contains(request.SearchTerm));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "categoryname":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CategoryName)
                                : query.OrderBy(x => x.CategoryName);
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
                            query = query.OrderBy(x => x.CategoryID);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.CategoryID);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Mst_Category>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_Category records.", ex);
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
