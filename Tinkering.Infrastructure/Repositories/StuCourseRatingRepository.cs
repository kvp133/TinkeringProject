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
    public class StuCourseRatingRepository : IBaseRepository<Stu_CourseRating>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_CourseRating> _stuCourseRating;

        public StuCourseRatingRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _stuCourseRating = _dbContext.Set<Stu_CourseRating>();
        }

        public IQueryable<Stu_CourseRating> Query()
        {
            try
            {
                return _stuCourseRating.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_CourseRating.", ex);
            }
        }

        public async Task<List<Stu_CourseRating>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _stuCourseRating
                    .Include(x => x.Course)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_CourseRating records.", ex);
            }
        }

        public async Task<List<Stu_CourseRating>> FindAsync(Expression<Func<Stu_CourseRating, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _stuCourseRating
                    .Include(x => x.Course)
                    .Where(predicate)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_CourseRating records.", ex);
            }
        }

        public async Task<Stu_CourseRating?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id is long longId)
                {
                    return await _stuCourseRating
                        .Include(x => x.Course)
                        .FirstOrDefaultAsync(x => x.RatingId == longId, cancellationToken);
                }
                else if (long.TryParse(id?.ToString(), out long parsedId))
                {
                    return await _stuCourseRating
                        .Include(x => x.Course)
                        .FirstOrDefaultAsync(x => x.RatingId == parsedId, cancellationToken);
                }
                else
                {
                    throw new ArgumentException($"Invalid id type: {id?.GetType()}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_CourseRating with id {id}.", ex);
            }
        }

        public async Task<Stu_CourseRating> AddAsync(Stu_CourseRating entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _stuCourseRating.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseRating due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseRating.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_CourseRating> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _stuCourseRating.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseRating range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseRating range.", ex);
            }
        }

        public async Task<Stu_CourseRating> UpdateAsync(Stu_CourseRating entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _stuCourseRating.FirstOrDefaultAsync(x => x.RatingId == entity.RatingId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Stu_CourseRating with id {entity.RatingId} was not found.");
                }
                _stuCourseRating.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseRating due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseRating.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_CourseRating> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _stuCourseRating.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseRating range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseRating range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_CourseRating entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _stuCourseRating.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseRating due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseRating.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_CourseRating> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _stuCourseRating.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseRating range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseRating range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_CourseRating, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _stuCourseRating.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_CourseRating.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_CourseRating, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _stuCourseRating.CountAsync(cancellationToken)
                    : await _stuCourseRating.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_CourseRating records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_CourseRating due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_CourseRating.", ex);
            }
        }

        public async Task<PagedResult<Stu_CourseRating>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_CourseRating, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _stuCourseRating.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "rating":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.Rating)
                                : query.OrderBy(x => x.Rating);
                            break;
                        case "ratingdate":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.RatingDate)
                                : query.OrderBy(x => x.RatingDate);
                            break;
                        case "helpfulcount":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.HelpfulCount)
                                : query.OrderBy(x => x.HelpfulCount);
                            break;
                        default:
                            query = query.OrderByDescending(x => x.RatingDate);
                            break;
                    }
                }
                else
                {
                    query = query.OrderByDescending(x => x.RatingDate);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .Include(x => x.Course)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_CourseRating>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_CourseRating records.", ex);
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

