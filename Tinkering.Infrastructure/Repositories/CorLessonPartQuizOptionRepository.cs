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
    public class CorLessonPartQuizOptionRepository : IBaseRepository<Cor_LessonPartQuizOption>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartQuizOption> _lessonPartQuizOption;

        public CorLessonPartQuizOptionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _lessonPartQuizOption = _dbContext.Set<Cor_LessonPartQuizOption>();
        }

        public IQueryable<Cor_LessonPartQuizOption> Query()
        {
            try
            {
                return _lessonPartQuizOption.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task<List<Cor_LessonPartQuizOption>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartQuizOption.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartQuizOption records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartQuizOption>> FindAsync(Expression<Func<Cor_LessonPartQuizOption, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartQuizOption.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartQuizOption records.", ex);
            }
        }

        public async Task<Cor_LessonPartQuizOption?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartQuizOption.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPartQuizOption with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPartQuizOption> AddAsync(Cor_LessonPartQuizOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _lessonPartQuizOption.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuizOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartQuizOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _lessonPartQuizOption.AddRangeAsync(entities, cancellationToken);
                // Don't call SaveChangesAsync here - let caller manage transaction
                // SaveChangesAsync will be called by the service layer after all entities are added
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuizOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuizOption range.", ex);
            }
        }

        public async Task<Cor_LessonPartQuizOption> UpdateAsync(Cor_LessonPartQuizOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartQuizOption.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuizOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartQuizOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartQuizOption.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuizOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuizOption range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartQuizOption entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartQuizOption.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuizOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartQuizOption> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartQuizOption.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuizOption range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuizOption range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartQuizOption, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartQuizOption.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartQuizOption, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _lessonPartQuizOption.CountAsync(cancellationToken)
                    : await _lessonPartQuizOption.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartQuizOption records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartQuizOption due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartQuizOption.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartQuizOption>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartQuizOption, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _lessonPartQuizOption.AsQueryable();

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

                return new PagedResult<Cor_LessonPartQuizOption>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartQuizOption records.", ex);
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
