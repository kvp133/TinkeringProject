using Tinkering.Domain.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public interface IVideoPermissionRepository
    {
        Task<Vid_VideoPermission?> GetPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default);
        Task<List<Vid_VideoPermission>> GetVideoPermissionsAsync(long videoId, CancellationToken cancellationToken = default);
        Task<Vid_VideoPermission> AddAsync(Vid_VideoPermission permission, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Vid_VideoPermission permission, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long permissionId, CancellationToken cancellationToken = default);
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
