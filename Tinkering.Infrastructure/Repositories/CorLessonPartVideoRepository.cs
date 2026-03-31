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
    public class CorLessonPartVideoRepository : IBaseRepository<Cor_LessonPartVideo>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartVideo> _lessonPartVideo;

        public CorLessonPartVideoRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _lessonPartVideo = _dbContext.Set<Cor_LessonPartVideo>();
        }

        public IQueryable<Cor_LessonPartVideo> Query()
        {
            try
            {
                return _lessonPartVideo.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartVideo.", ex);
            }
        }

        public async Task<List<Cor_LessonPartVideo>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartVideo.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartVideo records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartVideo>> FindAsync(Expression<Func<Cor_LessonPartVideo, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartVideo.Where(predicate).Include(x=>x.Video).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartVideo records.", ex);
            }
        }

        public async Task<Cor_LessonPartVideo?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartVideo.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPartVideo with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPartVideo> AddAsync(Cor_LessonPartVideo entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _lessonPartVideo.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartVideo due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartVideo.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartVideo> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _lessonPartVideo.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartVideo range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartVideo range.", ex);
            }
        }

        public async Task<Cor_LessonPartVideo> UpdateAsync(Cor_LessonPartVideo entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartVideo.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartVideo due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartVideo.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartVideo> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartVideo.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartVideo range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartVideo range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartVideo entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartVideo.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartVideo due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartVideo.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartVideo> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _lessonPartVideo.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartVideo range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartVideo range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartVideo, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartVideo.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartVideo.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartVideo, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _lessonPartVideo.CountAsync(cancellationToken)
                    : await _lessonPartVideo.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartVideo records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartVideo due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartVideo.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartVideo>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartVideo, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _lessonPartVideo.AsQueryable();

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

                return new PagedResult<Cor_LessonPartVideo>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartVideo records.", ex);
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
