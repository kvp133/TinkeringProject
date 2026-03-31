using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Infrastructure.Repositories
{
    public class PermissionRepository : IBaseRepository<Sys_Permission>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Sys_Permission> _permissions;

        public PermissionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _permissions = _dbContext.Set<Sys_Permission>();
        }

        /// <summary>
        /// Creates a queryable source for permissions.
        /// </summary>
        public IQueryable<Sys_Permission> Query()
        {
            try
            {
                return _permissions.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Retrieves all permissions.
        /// </summary>
        public async Task<List<Sys_Permission>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _permissions.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Sys_Permission records.", ex);
            }
        }

        /// <summary>
        /// Finds permissions matching a predicate.
        /// </summary>
        public async Task<List<Sys_Permission>> FindAsync(Expression<Func<Sys_Permission, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _permissions.Where(predicate).OrderBy(p => p.PermissionName).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Sys_Permission records.", ex);
            }
        }

        /// <summary>
        /// Retrieves a permission by its key.
        /// </summary>
        public async Task<Sys_Permission?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                var permissionCode = id.ToString();
                return await _permissions.FindAsync(new object[] { permissionCode! }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Sys_Permission with id {id}.", ex);
            }
        }

        /// <summary>
        /// Adds a permission entity and saves changes.
        /// </summary>
        public async Task<Sys_Permission> AddAsync(Sys_Permission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _permissions.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_Permission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Adds multiple permission entities and saves changes.
        /// </summary>
        public async Task AddRangeAsync(IEnumerable<Sys_Permission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _permissions.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_Permission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_Permission range.", ex);
            }
        }

        /// <summary>
        /// Updates a permission entity and saves changes.
        /// </summary>
        public async Task<Sys_Permission> UpdateAsync(Sys_Permission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _permissions.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_Permission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Updates multiple permission entities and saves changes.
        /// </summary>
        public async Task UpdateRangeAsync(IEnumerable<Sys_Permission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _permissions.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_Permission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_Permission range.", ex);
            }
        }

        /// <summary>
        /// Removes a permission entity and saves changes.
        /// </summary>
        public async Task RemoveAsync(Sys_Permission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _permissions.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_Permission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Removes multiple permission entities and saves changes.
        /// </summary>
        public async Task RemoveRangeAsync(IEnumerable<Sys_Permission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _permissions.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_Permission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_Permission range.", ex);
            }
        }

        /// <summary>
        /// Determines whether any permissions satisfy a condition.
        /// </summary>
        public async Task<bool> AnyAsync(Expression<Func<Sys_Permission, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _permissions.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Counts permissions, optionally filtered by a predicate.
        /// </summary>
        public async Task<int> CountAsync(Expression<Func<Sys_Permission, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _permissions.CountAsync(cancellationToken)
                    : await _permissions.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Sys_Permission records.", ex);
            }
        }

        /// <summary>
        /// Saves pending changes to the database.
        /// </summary>
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to save changes for Sys_Permission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Sys_Permission.", ex);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of permissions with search and sort.
        /// </summary>
        public async Task<PagedResult<Sys_Permission>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Sys_Permission, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _permissions.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.PermissionName.Contains(request.SearchTerm) || 
                                             x.PermissionCode.Contains(request.SearchTerm));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "permissionname":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.PermissionName)
                                : query.OrderBy(x => x.PermissionName);
                            break;
                        case "permissioncode":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.PermissionCode)
                                : query.OrderBy(x => x.PermissionCode);
                            break;
                        default:
                            query = query.OrderBy(x => x.PermissionCode);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.PermissionCode);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Sys_Permission>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Sys_Permission records.", ex);
            }
        }

        /// <summary>
        /// Begins a database transaction.
        /// </summary>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Commits the current database transaction.
        /// </summary>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.CommitTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Rolls back the current database transaction.
        /// </summary>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.RollbackTransactionAsync(cancellationToken);
        }
    }
}

