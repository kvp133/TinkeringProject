using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;

namespace Tinkering.Infrastructure.Repositories
{
    public class VideoPermissionRepository : IVideoPermissionRepository
    {
        private readonly ApplicationContextDB _context;

        public VideoPermissionRepository(ApplicationContextDB context)
        {
            _context = context;
        }

        public async Task<Vid_VideoPermission?> GetPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default)
        {
            return await _context.VideoPermissions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.VideoId == videoId && 
                                        x.UserId == userId && 
                                        x.PermissionType == permissionType && 
                                        x.FlagActive &&
                                        (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow), cancellationToken);
        }

        public async Task<List<Vid_VideoPermission>> GetVideoPermissionsAsync(long videoId, CancellationToken cancellationToken = default)
        {
            return await _context.VideoPermissions.AsNoTracking()
                .Where(x => x.VideoId == videoId && x.FlagActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<Vid_VideoPermission> AddAsync(Vid_VideoPermission permission, CancellationToken cancellationToken = default)
        {
            _context.VideoPermissions.Add(permission);
            await _context.SaveChangesAsync(cancellationToken);
            return permission;
        }

        public async Task<bool> UpdateAsync(Vid_VideoPermission permission, CancellationToken cancellationToken = default)
        {
            _context.VideoPermissions.Update(permission);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> DeleteAsync(long permissionId, CancellationToken cancellationToken = default)
        {
            var permission = await _context.VideoPermissions.FirstOrDefaultAsync(x => x.VideoPermissionId == permissionId && x.FlagActive, cancellationToken);
            if (permission == null) return false;

            permission.FlagActive = false;
            permission.LogUpdDTime = DateTime.UtcNow;
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
