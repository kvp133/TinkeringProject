using Tinkering.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Tinkering.Application.Interfaces
{
    public interface IVideoService
    {
        // Video upload and processing
        Task<Mst_Video> UploadVideoAsync(IFormFile videoFile, string ownerUserId, string title, string? description = null, CancellationToken cancellationToken = default);
        Task<Mst_Video> UploadVideoToBunnyAsync(IFormFile videoFile, string ownerUserId, string title, string? description = null, CancellationToken cancellationToken = default);
        Task<Mst_Video?> GetVideoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default);
        
        Task<Mst_Video?> GetByBunnyIdAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<bool> DeleteVideoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default);
        Task<List<Mst_Video>> GetUserVideosAsync(string userId, CancellationToken cancellationToken = default);
        Task<bool> UpdateVideoAsync(Mst_Video video, CancellationToken cancellationToken = default);

        // Video processing with FFmpeg
        Task<bool> ProcessVideoAsync(long videoId, CancellationToken cancellationToken = default);
        Task<string> GenerateThumbnailAsync(long videoId, CancellationToken cancellationToken = default);
        Task<Mst_Video?> GetVideoInfoAsync(long videoId, CancellationToken cancellationToken = default);

        // Video streaming
        Task<Stream?> GetVideoStreamAsync(long videoId, string requesterUserId, long? startByte = null, long? endByte = null, CancellationToken cancellationToken = default);
        Task<(long ContentLength, string ContentType, DateTime LastModified)> GetVideoStreamInfoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default);

        // Permission management
        Task<bool> GrantVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, DateTime? expiresAt = null, string? notes = null, CancellationToken cancellationToken = default);
        Task<bool> RevokeVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default);
        Task<bool> HasVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default);
        Task<List<Vid_VideoPermission>> GetVideoPermissionsAsync(long videoId, CancellationToken cancellationToken = default);
        Task<List<Mst_Video>> GetAccessibleVideosAsync(string userId, CancellationToken cancellationToken = default);

    }
}
