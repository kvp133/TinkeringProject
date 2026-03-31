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
    public class StuVideoProgressRepository : IBaseRepository<Stu_VideoProgress>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_VideoProgress> _videoProgresses;

        public StuVideoProgressRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _videoProgresses = _dbContext.Set<Stu_VideoProgress>();
        }

        public IQueryable<Stu_VideoProgress> Query()
        {
            try
            {
                return _videoProgresses.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_VideoProgress.", ex);
            }
        }

        public async Task<List<Stu_VideoProgress>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _videoProgresses.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_VideoProgress records.", ex);
            }
        }

        public async Task<List<Stu_VideoProgress>> FindAsync(Expression<Func<Stu_VideoProgress, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _videoProgresses.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_VideoProgress records.", ex);
            }
        }

        public async Task<Stu_VideoProgress?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _videoProgresses.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_VideoProgress with id {id}.", ex);
            }
        }

        public async Task<Stu_VideoProgress> AddAsync(Stu_VideoProgress entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _videoProgresses.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_VideoProgress due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_VideoProgress.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_VideoProgress> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _videoProgresses.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_VideoProgress range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_VideoProgress range.", ex);
            }
        }

        public async Task<Stu_VideoProgress> UpdateAsync(Stu_VideoProgress entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _videoProgresses.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_VideoProgress due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_VideoProgress.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_VideoProgress> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _videoProgresses.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_VideoProgress range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_VideoProgress range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_VideoProgress entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _videoProgresses.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_VideoProgress due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_VideoProgress.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_VideoProgress> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _videoProgresses.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_VideoProgress range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_VideoProgress range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_VideoProgress, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _videoProgresses.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_VideoProgress.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_VideoProgress, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _videoProgresses.CountAsync(cancellationToken)
                    : await _videoProgresses.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_VideoProgress records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_VideoProgress due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_VideoProgress.", ex);
            }
        }

        public async Task<PagedResult<Stu_VideoProgress>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_VideoProgress, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _videoProgresses.AsQueryable();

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

                return new PagedResult<Stu_VideoProgress>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_VideoProgress records.", ex);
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

