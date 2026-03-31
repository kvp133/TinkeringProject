using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.Domain.Models.Common;
using Tinkering.Domain.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Tinkering.Infrastructure.Repositories
{
    public interface IMstCourseRepository
    {
        Task<IQueryable<Mst_Course>> Query();
        Task<Mst_Course?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
        Task<List<Mst_Course?>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<Mst_Course>> FindAsync(Expression<Func<Mst_Course, bool>> predicate, CancellationToken cancellationToken = default);
        Task<Mst_Course> AddAsync(Mst_Course entity, CancellationToken cancellationToken = default);
        Task<Mst_Course> UpdateAsync(Mst_Course entity, CancellationToken cancellationToken = default);
        Task<Mst_Course> DeleteAsync(Mst_Course entity, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<Mst_Course, bool>> predicate, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<Mst_Course, bool>>? predicate = null, CancellationToken cancellationToken = default);
        Task<PagedResult<Mst_Course>> GetPagedAsync(PagedRequest request, Expression<Func<Mst_Course, bool>>? predicate = null, CancellationToken cancellationToken = default);

        // Begin Transaction
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        // Commit Transaction
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        // Rollback Transaction
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}