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
    public class MstVideoRepository : IBaseRepository<Mst_Video>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Video> _video;

        public MstVideoRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _video = _dbContext.Set<Mst_Video>();
        }

        public IQueryable<Mst_Video> Query()
        {
            try
            {
                return _video.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_Video.", ex);
            }
        }

        public async Task<List<Mst_Video>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _video.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_Video records.", ex);
            }
        }

        public async Task<List<Mst_Video>> FindAsync(Expression<Func<Mst_Video, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _video.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Video records.", ex);
            }
        }

        public async Task<Mst_Video?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _video.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Video with id {id}.", ex);
            }
        }

        public async Task<Mst_Video> AddAsync(Mst_Video entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _video.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Video due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Video.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_Video> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _video.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Video range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Video range.", ex);
            }
        }

        public async Task<Mst_Video> UpdateAsync(Mst_Video entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _video.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Video due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Video.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_Video> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _video.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Video range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Video range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_Video entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _video.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Video due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Video.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_Video> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _video.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Video range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Video range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Video, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _video.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Video.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Video, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _video.CountAsync(cancellationToken)
                    : await _video.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Video records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Mst_Video due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_Video.", ex);
            }
        }

        public async Task<PagedResult<Mst_Video>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_Video, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _video.AsQueryable();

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

                return new PagedResult<Mst_Video>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_Video records.", ex);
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
