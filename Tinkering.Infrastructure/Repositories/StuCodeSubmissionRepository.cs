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
    public class StuCodeSubmissionRepository : IBaseRepository<Stu_CodeSubmission>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_CodeSubmission> _codeSubmissions;

        public StuCodeSubmissionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _codeSubmissions = _dbContext.Set<Stu_CodeSubmission>();
        }

        public IQueryable<Stu_CodeSubmission> Query()
        {
            try
            {
                return _codeSubmissions.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_CodeSubmission.", ex);
            }
        }

        public async Task<List<Stu_CodeSubmission>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codeSubmissions
                    .Include(x => x.LessonPartCode)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Stu_CodeSubmission records.", ex);
            }
        }

        public async Task<List<Stu_CodeSubmission>> FindAsync(Expression<Func<Stu_CodeSubmission, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codeSubmissions
                    .Where(predicate)
                    .Include(x => x.LessonPartCode)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_CodeSubmission records.", ex);
            }
        }

        public async Task<Stu_CodeSubmission?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                // Stu_CodeSubmission has composite key (CodeSubmissionId, Language)
                // If id is a tuple or array, use it directly; otherwise try to find by CodeSubmissionId only
                if (id is ValueTuple<long, string> tuple)
                {
                    return await _codeSubmissions
                        .Include(x => x.LessonPartCode)
                        .FirstOrDefaultAsync(x => x.CodeSubmissionId == tuple.Item1 && x.Language == tuple.Item2, cancellationToken);
                }
                else if (id is object[] keyArray && keyArray.Length == 2)
                {
                    var codeSubmissionId = Convert.ToInt64(keyArray[0]);
                    var language = keyArray[1]?.ToString() ?? string.Empty;
                    return await _codeSubmissions
                        .Include(x => x.LessonPartCode)
                        .FirstOrDefaultAsync(x => x.CodeSubmissionId == codeSubmissionId && x.Language == language, cancellationToken);
                }
                else
                {
                    // Fallback: try to find by CodeSubmissionId only
                    var codeSubmissionId = Convert.ToInt64(id);
                    return await _codeSubmissions
                        .Include(x => x.LessonPartCode)
                        .FirstOrDefaultAsync(x => x.CodeSubmissionId == codeSubmissionId, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_CodeSubmission with id {id}.", ex);
            }
        }

        public async Task<Stu_CodeSubmission> AddAsync(Stu_CodeSubmission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _codeSubmissions.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CodeSubmission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CodeSubmission.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_CodeSubmission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _codeSubmissions.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CodeSubmission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CodeSubmission range.", ex);
            }
        }

        public async Task<Stu_CodeSubmission> UpdateAsync(Stu_CodeSubmission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _codeSubmissions.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CodeSubmission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CodeSubmission.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_CodeSubmission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _codeSubmissions.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CodeSubmission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CodeSubmission range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_CodeSubmission entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _codeSubmissions.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CodeSubmission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CodeSubmission.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_CodeSubmission> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _codeSubmissions.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CodeSubmission range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CodeSubmission range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_CodeSubmission, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _codeSubmissions.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_CodeSubmission.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Stu_CodeSubmission, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _codeSubmissions.CountAsync(cancellationToken)
                    : await _codeSubmissions.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_CodeSubmission records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_CodeSubmission due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_CodeSubmission.", ex);
            }
        }

        public async Task<PagedResult<Stu_CodeSubmission>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_CodeSubmission, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _codeSubmissions.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Include(x => x.LessonPartCode)
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_CodeSubmission>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_CodeSubmission records.", ex);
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

