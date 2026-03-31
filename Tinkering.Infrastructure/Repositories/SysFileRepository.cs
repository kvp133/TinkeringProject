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
    public class SysFileRepository : IBaseRepository<Sys_File>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Sys_File> _sysFile;

        public SysFileRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _sysFile = _dbContext.Set<Sys_File>();
        }

        public IQueryable<Sys_File> Query()
        {
            try
            {
                return _sysFile.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Sys_File.", ex);
            }
        }

        public async Task<List<Sys_File>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _sysFile.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Sys_File records.", ex);
            }
        }

        public async Task<List<Sys_File>> FindAsync(Expression<Func<Sys_File, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _sysFile.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Sys_File records.", ex);
            }
        }

        public async Task<Sys_File?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _sysFile.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Sys_File with id {id}.", ex);
            }
        }

        public async Task<Sys_File> AddAsync(Sys_File entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _sysFile.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_File due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_File.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Sys_File> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _sysFile.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_File range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_File range.", ex);
            }
        }

        public async Task<Sys_File> UpdateAsync(Sys_File entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _sysFile.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_File due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_File.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Sys_File> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _sysFile.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_File range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_File range.", ex);
            }
        }

        public async Task RemoveAsync(Sys_File entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _sysFile.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_File due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_File.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Sys_File> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _sysFile.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_File range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_File range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Sys_File, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _sysFile.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Sys_File.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Sys_File, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _sysFile.CountAsync(cancellationToken)
                    : await _sysFile.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Sys_File records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Sys_File due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Sys_File.", ex);
            }
        }

        public async Task<PagedResult<Sys_File>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Sys_File, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _sysFile.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Sys_File>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Sys_File records.", ex);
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
