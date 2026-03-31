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
    public class StuQuizResultOptionRepository : IBaseRepository<Stu_QuizResultOption>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_QuizResultOption> _quizResultOptions;

        public StuQuizResultOptionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _quizResultOptions = _dbContext.Set<Stu_QuizResultOption>();
        }

        public IQueryable<Stu_QuizResultOption> Query()
        {
            try
            {
                return _quizResultOptions.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_QuizResultOption.", ex);
            }
        }

        public async Task<List<Stu_QuizResultOption>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResultOptions
                    .Include(x => x.Option)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_QuizResultOption records.", ex);
            }
        }

        public async Task<List<Stu_QuizResultOption>> FindAsync(Expression<Func<Stu_QuizResultOption, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResultOptions
                    .Where(predicate)
                    .Include(x => x.Option)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_QuizResultOption records.", ex);
            }
        }

        public async Task<Stu_QuizResultOption?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResultOptions
                    .Include(x => x.Option)
                    .FirstOrDefaultAsync(x => x.QuizResultOptionId == Convert.ToInt64(id), cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_QuizResultOption with id {id}.", ex);
            }
        }

        public async Task<Stu_QuizResultOption> AddAsync(Stu_QuizResultOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizResultOptions.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResultOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResultOption.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_QuizResultOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizResultOptions.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResultOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_QuizResultOption range.", ex);
            }
        }

        public async Task<Stu_QuizResultOption> UpdateAsync(Stu_QuizResultOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResultOptions.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResultOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResultOption.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_QuizResultOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResultOptions.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResultOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_QuizResultOption range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_QuizResultOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResultOptions.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResultOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResultOption.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_QuizResultOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _quizResultOptions.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResultOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_QuizResultOption range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_QuizResultOption, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizResultOptions.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_QuizResultOption.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_QuizResultOption, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _quizResultOptions.CountAsync(cancellationToken)
                    : await _quizResultOptions.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_QuizResultOption records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_QuizResultOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_QuizResultOption.", ex);
            }
        }

        public async Task<PagedResult<Stu_QuizResultOption>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_QuizResultOption, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _quizResultOptions.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Include(x => x.Option)
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_QuizResultOption>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_QuizResultOption records.", ex);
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

