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
    public class PayTransactionRepository : IBaseRepository<Pay_Transaction>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Pay_Transaction> _transactions;

        public PayTransactionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _transactions = _dbContext.Set<Pay_Transaction>();
        }

        public IQueryable<Pay_Transaction> Query()
        {
            try
            {
                return _transactions.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Pay_Transaction.", ex);
            }
        }

        public async Task<List<Pay_Transaction>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _transactions.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Pay_Transaction records.", ex);
            }
        }

        public async Task<List<Pay_Transaction>> FindAsync(Expression<Func<Pay_Transaction, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _transactions.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Pay_Transaction records.", ex);
            }
        }

        public async Task<Pay_Transaction?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _transactions.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Pay_Transaction with id {id}.", ex);
            }
        }

        public async Task<Pay_Transaction> AddAsync(Pay_Transaction entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _transactions.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Transaction due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Transaction.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Pay_Transaction> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _transactions.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Transaction range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Transaction range.", ex);
            }
        }

        public async Task<Pay_Transaction> UpdateAsync(Pay_Transaction entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _transactions.AsNoTracking().FirstOrDefaultAsync(x => x.TransactionId == entity.TransactionId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Pay_Transaction with id {entity.TransactionId} was not found.");
                }

                _transactions.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Transaction due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Transaction.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Pay_Transaction> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.TransactionId).ToList();

                // Check existence for all ids
                var existingIds = await _transactions.Where(x => ids.Contains(x.TransactionId)).Select(x => x.TransactionId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Pay_Transaction id(s) not found: {string.Join(", ", missingIds)}");
                }

                _transactions.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Transaction range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Transaction range.", ex);
            }
        }

        public async Task RemoveAsync(Pay_Transaction entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _transactions.FirstOrDefaultAsync(x => x.TransactionId == entity.TransactionId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Pay_Transaction with id {entity.TransactionId} was not found.");
                }
                _transactions.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Transaction due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Transaction.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Pay_Transaction> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.TransactionId).ToList();
                var existing = await _transactions.Where(x => ids.Contains(x.TransactionId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.TransactionId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Pay_Transaction id(s) not found: {string.Join(", ", missingIds)}");
                }
                _transactions.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Transaction range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Transaction range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Pay_Transaction, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _transactions.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Pay_Transaction.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Pay_Transaction, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _transactions.CountAsync(cancellationToken)
                    : await _transactions.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Pay_Transaction records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Pay_Transaction due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Pay_Transaction.", ex);
            }
        }

        public async Task<PagedResult<Pay_Transaction>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Pay_Transaction, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _transactions.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => 
                        x.ProviderTransactionCode.Contains(request.SearchTerm) ||
                        x.Provider.Contains(request.SearchTerm) ||
                        x.Status.Contains(request.SearchTerm) ||
                        (x.Method != null && x.Method.Contains(request.SearchTerm)));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "transactionid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.TransactionId)
                                : query.OrderBy(x => x.TransactionId);
                            break;
                        case "orderid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.OrderId)
                                : query.OrderBy(x => x.OrderId);
                            break;
                        case "providertransactioncode":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.ProviderTransactionCode)
                                : query.OrderBy(x => x.ProviderTransactionCode);
                            break;
                        case "provider":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Provider)
                                : query.OrderBy(x => x.Provider);
                            break;
                        case "amount":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Amount)
                                : query.OrderBy(x => x.Amount);
                            break;
                        case "status":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Status)
                                : query.OrderBy(x => x.Status);
                            break;
                        case "method":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Method)
                                : query.OrderBy(x => x.Method);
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

                return new PagedResult<Pay_Transaction>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Pay_Transaction records.", ex);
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
