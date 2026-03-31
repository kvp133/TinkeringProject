using Tinkering.Domain.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public interface IVideoRepository
    {
        Task<Mst_Video> AddAsync(Mst_Video video, CancellationToken cancellationToken = default);
        Task<Mst_Video?> GetByIdAsync(long videoId, CancellationToken cancellationToken = default);

        Task<Mst_Video?> GetByBunnyIdAsync(string videoBunnyId, CancellationToken cancellationToken = default);
        Task<Mst_Video?> GetByIdWithTrackingAsync(long videoId, CancellationToken cancellationToken = default);
        Task<List<Mst_Video>> GetByOwnerIdAsync(string ownerId, CancellationToken cancellationToken = default);
        Task<List<Mst_Video>> GetAccessibleVideosAsync(string userId, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Mst_Video video, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long videoId, CancellationToken cancellationToken = default);
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
