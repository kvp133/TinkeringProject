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
    public class PayOrderRepository : IBaseRepository<Pay_Order>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Pay_Order> _orders;

        public PayOrderRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _orders = _dbContext.Set<Pay_Order>();
        }

        public IQueryable<Pay_Order> Query()
        {
            try
            {
                return _orders.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Pay_Order.", ex);
            }
        }

        public async Task<List<Pay_Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _orders.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Pay_Order records.", ex);
            }
        }

        public async Task<List<Pay_Order>> FindAsync(Expression<Func<Pay_Order, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _orders.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Pay_Order records.", ex);
            }
        }

        public async Task<Pay_Order?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _orders.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Pay_Order with id {id}.", ex);
            }
        }

        public async Task<Pay_Order> AddAsync(Pay_Order entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by OrderCode before creating
                var exists = await _orders.AnyAsync(x => x.OrderCode == entity.OrderCode, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Order with code '{entity.OrderCode}' already exists.");
                }

                await _orders.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Order due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Order.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Pay_Order> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var codes = entities.Select(e => e.OrderCode).ToList();
                var duplicateInput = codes
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate OrderCode '{duplicateInput}' found in input.");
                }

                var existingCodes = await _orders.Where(x => codes.Contains(x.OrderCode))
                    .Select(x => x.OrderCode)
                    .ToListAsync(cancellationToken);
                if (existingCodes.Any())
                {
                    throw new InvalidOperationException($"OrderCode(s) already exist: {string.Join(", ", existingCodes)}");
                }

                await _orders.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Order range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Pay_Order range.", ex);
            }
        }

        public async Task<Pay_Order> UpdateAsync(Pay_Order entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _orders.AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == entity.OrderId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Pay_Order with id {entity.OrderId} was not found.");
                }

                // Prevent duplicate OrderCode on other records
                var codeTaken = await _orders.AnyAsync(x => x.OrderCode == entity.OrderCode && x.OrderId != entity.OrderId, cancellationToken);
                if (codeTaken)
                {
                    throw new InvalidOperationException($"Order with code '{entity.OrderCode}' already exists.");
                }

                _orders.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Order due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Order.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Pay_Order> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.OrderId).ToList();
                var codes = entities.Select(e => e.OrderCode).ToList();

                var duplicateInputCode = codes
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputCode != null)
                {
                    throw new InvalidOperationException($"Duplicate OrderCode '{duplicateInputCode}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _orders.Where(x => ids.Contains(x.OrderId)).Select(x => x.OrderId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Pay_Order id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate OrderCode with others
                var takenCodes = await _orders
                    .Where(x => codes.Contains(x.OrderCode) && !ids.Contains(x.OrderId))
                    .Select(x => x.OrderCode)
                    .ToListAsync(cancellationToken);
                if (takenCodes.Any())
                {
                    throw new InvalidOperationException($"OrderCode(s) already exist: {string.Join(", ", takenCodes)}");
                }

                _orders.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Order range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Pay_Order range.", ex);
            }
        }

        public async Task RemoveAsync(Pay_Order entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _orders.FirstOrDefaultAsync(x => x.OrderId == entity.OrderId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Pay_Order with id {entity.OrderId} was not found.");
                }
                _orders.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Order due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Order.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Pay_Order> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.OrderId).ToList();
                var existing = await _orders.Where(x => ids.Contains(x.OrderId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.OrderId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Pay_Order id(s) not found: {string.Join(", ", missingIds)}");
                }
                _orders.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Order range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Pay_Order range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Pay_Order, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _orders.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Pay_Order.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Pay_Order, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _orders.CountAsync(cancellationToken)
                    : await _orders.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Pay_Order records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Pay_Order due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Pay_Order.", ex);
            }
        }

        public async Task<PagedResult<Pay_Order>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Pay_Order, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _orders
                    .Include(x => x.Course)
                    .AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => 
                        x.OrderCode.Contains(request.SearchTerm) ||
                        x.UserId.Contains(request.SearchTerm) ||
                        (x.CourseTitleSnapshot != null && x.CourseTitleSnapshot.Contains(request.SearchTerm)) ||
                        x.Status.Contains(request.SearchTerm));
                }
                

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "ordercode":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.OrderCode)
                                : query.OrderBy(x => x.OrderCode);
                            break;
                        case "userid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.UserId)
                                : query.OrderBy(x => x.UserId);
                            break;
                        case "totalamount":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.TotalAmount)
                                : query.OrderBy(x => x.TotalAmount);
                            break;
                        case "status":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Status)
                                : query.OrderBy(x => x.Status);
                            break;
                        case "createdtime":
                        case "createddtime":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        case "expiresat":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.ExpiresAt)
                                : query.OrderBy(x => x.ExpiresAt);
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

                return new PagedResult<Pay_Order>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Pay_Order records.", ex);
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
