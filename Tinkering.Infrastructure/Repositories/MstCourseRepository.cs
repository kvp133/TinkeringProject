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
    public class MstCourseRepository : IMstCourseRepository
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Course> _courses;

        public MstCourseRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _courses = _dbContext.Set<Mst_Course>();
        }
        public async Task<Mst_Course> AddAsync(Mst_Course entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _courses.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Course.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_Course, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courses.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_Course.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_Course, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _courses.CountAsync(cancellationToken)
                    : await _courses.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_Course.", ex);
            }
        }

        public async Task<Mst_Course> DeleteAsync(Mst_Course entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _courses.FirstOrDefaultAsync(x => x.CourseID == entity.CourseID, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_Course with id {entity.CourseID} was not found.");
                }
                _courses.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Course due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Course.", ex);
            }
        }

        public async Task<List<Mst_Course>> FindAsync(Expression<Func<Mst_Course, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courses.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_Course.", ex);
            }
        }

        public async Task<List<Mst_Course>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courses.Include(x => x.Category).Include(x => x.Level).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to get all Mst_Course.", ex);
            }
        }

        public async Task<Mst_Course?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                // Convert id to long for proper comparison
                if (id is long longId)
                {
                    return await _courses.Include(x => x.Category).Include(x => x.Level).FirstOrDefaultAsync(x => x.CourseID == longId, cancellationToken);
                }
                else if (long.TryParse(id?.ToString(), out long parsedId))
                {
                    return await _courses.Include(x => x.Category).Include(x => x.Level).FirstOrDefaultAsync(x => x.CourseID == parsedId, cancellationToken);
                }
                else
                {
                    throw new ArgumentException($"Invalid id type: {id?.GetType()}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_Course with id {id}.", ex);
            }
        }

		public async Task<PagedResult<Mst_Course>> GetPagedAsync(
			PagedRequest request,
			Expression<Func<Mst_Course, bool>>? predicate = null,
			CancellationToken cancellationToken = default)
		{
			try
			{
				var query = _courses.AsQueryable();

				// Apply predicate filter if provided
				if (predicate != null)
				{
					query = query.Where(predicate);
				}

				// Apply search term if provided
				if (!string.IsNullOrEmpty(request.SearchTerm))
				{
					query = query.Where(x => x.CourseTitle.Contains(request.SearchTerm));
				}

				// Get total count before pagination
				var totalCount = await query.CountAsync(cancellationToken);

				// Apply sorting
				if (!string.IsNullOrEmpty(request.SortBy))
				{
					switch (request.SortBy.ToLower())
					{
						case "coursetitle":
							query = request.SortDescending
								? query.OrderByDescending(x => x.CourseTitle)
								: query.OrderBy(x => x.CourseTitle);
							break;
						case "createdtime":
							query = request.SortDescending
								? query.OrderByDescending(x => x.CreateDTime)
								: query.OrderBy(x => x.CreateDTime);
							break;
						case "flagactive":
							query = request.SortDescending
								? query.OrderByDescending(x => x.FlagActive)
								: query.OrderBy(x => x.FlagActive);
							break;
						default:
							query = query.OrderBy(x => x.CourseID);
							break;
					}
				}
				else
				{
					query = query.OrderBy(x => x.CourseID);
				}

				// Apply pagination
				var skip = (request.PageNumber - 1) * request.PageSize;
				var data = await query
					.Skip(skip)
					.Take(request.PageSize)
					.Include(x => x.Category)
					.Include(x => x.Level)
					.ToListAsync(cancellationToken);

				return new PagedResult<Mst_Course>
				{
					Data = data,
					TotalCount = totalCount,
					PageNumber = request.PageNumber,
					PageSize = request.PageSize
				};
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Failed to retrieve paged Mst_Course.", ex);
			}
		}

		public Task<IQueryable<Mst_Course>> Query()
        {
			try
			{
				return Task.FromResult(_courses.AsQueryable());
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Failed to create query for Mst_Course.", ex);
			}
        }

        public async Task<Mst_Course> UpdateAsync(Mst_Course entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _courses.FirstOrDefaultAsync(x => x.CourseID == entity.CourseID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_Course with id {entity.CourseID} was not found.");
                }
                _courses.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Course due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_Course.", ex);
            }

        }
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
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