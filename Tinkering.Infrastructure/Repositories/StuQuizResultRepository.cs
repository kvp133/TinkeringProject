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
    public class StuQuizResultRepository : IBaseRepository<Stu_QuizResult>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_QuizResult> _quizResults;

        public StuQuizResultRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _quizResults = _dbContext.Set<Stu_QuizResult>();
        }

        public IQueryable<Stu_QuizResult> Query()
        {
            try
            {
                return _quizResults.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_QuizResult.", ex);
            }
        }

        public async Task<List<Stu_QuizResult>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResults
                    .Include(x => x.SelectedOptions)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_QuizResult records.", ex);
            }
        }

        public async Task<List<Stu_QuizResult>> FindAsync(Expression<Func<Stu_QuizResult, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResults
                    .Where(predicate)
                    .Include(x => x.SelectedOptions)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_QuizResult records.", ex);
            }
        }

        public async Task<Stu_QuizResult?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResults
                    .Include(x => x.SelectedOptions)
                    .FirstOrDefaultAsync(x => x.QuizResultId == Convert.ToInt64(id), cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_QuizResult with id {id}.", ex);
            }
        }

        public async Task<Stu_QuizResult> AddAsync(Stu_QuizResult entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizResults.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResult due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResult.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_QuizResult> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizResults.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResult range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResult range.", ex);
            }
        }

        public async Task<Stu_QuizResult> UpdateAsync(Stu_QuizResult entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResults.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResult due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResult.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_QuizResult> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResults.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResult range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResult range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_QuizResult entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResults.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResult due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResult.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_QuizResult> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResults.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResult range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResult range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_QuizResult, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResults.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_QuizResult.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_QuizResult, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _quizResults.CountAsync(cancellationToken)
                    : await _quizResults.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_QuizResult records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_QuizResult due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_QuizResult.", ex);
            }
        }

        public async Task<PagedResult<Stu_QuizResult>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_QuizResult, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _quizResults.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Include(x => x.SelectedOptions)
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_QuizResult>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_QuizResult records.", ex);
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

