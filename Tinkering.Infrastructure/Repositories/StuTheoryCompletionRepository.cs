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
    public class StuTheoryCompletionRepository : IBaseRepository<Stu_TheoryCompletion>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_TheoryCompletion> _theoryCompletions;

        public StuTheoryCompletionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _theoryCompletions = _dbContext.Set<Stu_TheoryCompletion>();
        }

        public IQueryable<Stu_TheoryCompletion> Query()
        {
            try
            {
                return _theoryCompletions.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_TheoryCompletion.", ex);
            }
        }

        public async Task<List<Stu_TheoryCompletion>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theoryCompletions.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_TheoryCompletion records.", ex);
            }
        }

        public async Task<List<Stu_TheoryCompletion>> FindAsync(Expression<Func<Stu_TheoryCompletion, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theoryCompletions.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_TheoryCompletion records.", ex);
            }
        }

        public async Task<Stu_TheoryCompletion?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theoryCompletions.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_TheoryCompletion with id {id}.", ex);
            }
        }

        public async Task<Stu_TheoryCompletion> AddAsync(Stu_TheoryCompletion entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _theoryCompletions.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_TheoryCompletion due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_TheoryCompletion.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_TheoryCompletion> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _theoryCompletions.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_TheoryCompletion range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_TheoryCompletion range.", ex);
            }
        }

        public async Task<Stu_TheoryCompletion> UpdateAsync(Stu_TheoryCompletion entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _theoryCompletions.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_TheoryCompletion due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_TheoryCompletion.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_TheoryCompletion> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _theoryCompletions.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_TheoryCompletion range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_TheoryCompletion range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_TheoryCompletion entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _theoryCompletions.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_TheoryCompletion due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_TheoryCompletion.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_TheoryCompletion> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _theoryCompletions.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_TheoryCompletion range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_TheoryCompletion range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_TheoryCompletion, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theoryCompletions.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_TheoryCompletion.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_TheoryCompletion, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _theoryCompletions.CountAsync(cancellationToken)
                    : await _theoryCompletions.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_TheoryCompletion records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_TheoryCompletion due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_TheoryCompletion.", ex);
            }
        }

        public async Task<PagedResult<Stu_TheoryCompletion>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_TheoryCompletion, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _theoryCompletions.AsQueryable();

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

                return new PagedResult<Stu_TheoryCompletion>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_TheoryCompletion records.", ex);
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

