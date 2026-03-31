using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;

namespace Tinkering.Infrastructure.Repositories
{
    public class VideoRepository : IVideoRepository
    {
        private readonly ApplicationContextDB _context;

        public VideoRepository(ApplicationContextDB context)
        {
            _context = context;
        }

        public async Task<Mst_Video> AddAsync(Mst_Video video, CancellationToken cancellationToken = default)
        {
            _context.Videos.Add(video);
            await _context.SaveChangesAsync(cancellationToken);
            return video;
        }

        public async Task<Mst_Video?> GetByIdAsync(long videoId, CancellationToken cancellationToken = default)
        {
            return await _context.Videos.AsNoTracking()
                .FirstOrDefaultAsync(x => x.VideoId == videoId && x.FlagActive, cancellationToken);
        }
        
        public async Task<Mst_Video?> GetByBunnyIdAsync(string BunnyId, CancellationToken cancellationToken = default)
        {
            return await _context.Videos.AsNoTracking()
                .FirstOrDefaultAsync(x => x.BunnyVideoId == BunnyId && x.FlagActive, cancellationToken);
        }
        public async Task<Mst_Video?> GetByIdWithTrackingAsync(long videoId, CancellationToken cancellationToken = default)
        {
            return await _context.Videos
                .FirstOrDefaultAsync(x => x.VideoId == videoId && x.FlagActive, cancellationToken);
        }

        public async Task<List<Mst_Video>> GetByOwnerIdAsync(string ownerId, CancellationToken cancellationToken = default)
        {
            return await _context.Videos.AsNoTracking()
                .Where(x => x.OwnerUserId == ownerId && x.FlagActive)
                .OrderByDescending(x => x.CreateDTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Mst_Video>> GetAccessibleVideosAsync(string userId, CancellationToken cancellationToken = default)
        {
            var ownedVideos = await _context.Videos.AsNoTracking()
                .Where(x => x.OwnerUserId == userId && x.FlagActive)
                .ToListAsync(cancellationToken);

            var permittedVideos = await _context.Videos.AsNoTracking()
                .Where(x => x.FlagActive && 
                           x.OwnerUserId != userId &&
                           x.VideoPermissions.Any(p => p.UserId == userId && p.FlagActive && 
                                                      (p.ExpiresAt == null || p.ExpiresAt > DateTime.UtcNow) &&
                                                      p.PermissionType == Vid_VideoPermission.VideoPermissionType.View))
                .ToListAsync(cancellationToken);

            return ownedVideos.Concat(permittedVideos).DistinctBy(x => x.VideoId).ToList();
        }

        public async Task<bool> UpdateAsync(Mst_Video video, CancellationToken cancellationToken = default)
        {
            _context.Videos.Update(video);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> DeleteAsync(long videoId, CancellationToken cancellationToken = default)
        {
            var video = await _context.Videos.FirstOrDefaultAsync(x => x.VideoId == videoId && x.FlagActive, cancellationToken);
            if (video == null) return false;

            video.FlagActive = false;
            video.LogUpdDTime = DateTime.UtcNow;
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
