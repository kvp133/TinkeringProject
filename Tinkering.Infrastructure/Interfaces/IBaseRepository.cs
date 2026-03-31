using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Infrastructure.Repositories
{
	public interface IBaseRepository<TEntity> where TEntity : class
	{
		IQueryable<TEntity> Query();

		Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

		Task<List<TEntity>> FindAsync(
			Expression<Func<TEntity, bool>> predicate,
			CancellationToken cancellationToken = default);

		Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);

		Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

		Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

		Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

		Task UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

		Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);

		Task RemoveRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

		Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

		Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);

		Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

		Task<PagedResult<TEntity>> GetPagedAsync(
			PagedRequest request,
			Expression<Func<TEntity, bool>>? predicate = null,
			CancellationToken cancellationToken = default);
        // Begin Transaction
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        // Commit Transaction
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        // Rollback Transaction
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
