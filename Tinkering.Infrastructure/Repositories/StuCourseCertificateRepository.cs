using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public class StuCourseCertificateRepository : IBaseRepository<Stu_CourseCertificate>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Stu_CourseCertificate> _certificates;

        public StuCourseCertificateRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _certificates = _dbContext.Set<Stu_CourseCertificate>();
        }

        public IQueryable<Stu_CourseCertificate> Query()
        {
            try
            {
                return _certificates.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Stu_CourseCertificate.", ex);
            }
        }

        public async Task<List<Stu_CourseCertificate>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _certificates
                    .Include(x => x.Course)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve Stu_CourseCertificate records.", ex);
            }
        }

        public async Task<List<Stu_CourseCertificate>> FindAsync(
            Expression<Func<Stu_CourseCertificate, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await _certificates
                    .Where(predicate)
                    .Include(x => x.Course)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Stu_CourseCertificate records.", ex);
            }
        }

        public async Task<Stu_CourseCertificate?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                var certificateId = Convert.ToInt64(id);
                return await _certificates
                    .Include(x => x.Course)
                    .FirstOrDefaultAsync(x => x.CertificateId == certificateId, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Stu_CourseCertificate with id {id}.", ex);
            }
        }

        public async Task<Stu_CourseCertificate> AddAsync(Stu_CourseCertificate entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _certificates.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseCertificate due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseCertificate.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Stu_CourseCertificate> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _certificates.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseCertificate range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Stu_CourseCertificate range.", ex);
            }
        }

        public async Task<Stu_CourseCertificate> UpdateAsync(Stu_CourseCertificate entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _certificates.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseCertificate due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseCertificate.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Stu_CourseCertificate> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _certificates.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseCertificate range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Stu_CourseCertificate range.", ex);
            }
        }

        public async Task RemoveAsync(Stu_CourseCertificate entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _certificates.Remove(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseCertificate due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseCertificate.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Stu_CourseCertificate> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                _certificates.RemoveRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseCertificate range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Stu_CourseCertificate range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Stu_CourseCertificate, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _certificates.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Stu_CourseCertificate.", ex);
            }
        }

        public async Task<int> CountAsync(
            Expression<Func<Stu_CourseCertificate, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _certificates.CountAsync(cancellationToken)
                    : await _certificates.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Stu_CourseCertificate records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Stu_CourseCertificate due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Stu_CourseCertificate.", ex);
            }
        }

        public async Task<PagedResult<Stu_CourseCertificate>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Stu_CourseCertificate, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _certificates.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                var totalCount = await query.CountAsync(cancellationToken);
                var skip = (request.PageNumber - 1) * request.PageSize;

                var data = await query
                    .Include(x => x.Course)
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Stu_CourseCertificate>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Stu_CourseCertificate records.", ex);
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
