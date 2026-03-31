using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.DTO;
using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Application.Services
{
    public class VideoService : IVideoService
    {
        private readonly IVideoRepository _videoRepository;
        private readonly IVideoPermissionRepository _permissionRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<VideoService> _logger;
        private readonly ApplicationContextDB _dbContext;
        private readonly IBunnyService _bunnyService;
        private readonly UserManager<ApplicationUser> _userManager;
        public VideoService(IVideoRepository videoRepository, IVideoPermissionRepository permissionRepository, IWebHostEnvironment environment, ILogger<VideoService> logger, ApplicationContextDB dbContext, IBunnyService bunnyService, UserManager<ApplicationUser> userManager)
        {
            _videoRepository = videoRepository;
            _permissionRepository = permissionRepository;
            _environment = environment;
            _logger = logger;
            _dbContext = dbContext;
            _bunnyService = bunnyService;
            _userManager = userManager;
        }

        public async Task<Mst_Video> UploadVideoAsync(IFormFile videoFile, string ownerUserId, string title, string? description = null, CancellationToken cancellationToken = default)
        {
            if (videoFile == null || videoFile.Length == 0) 
                throw new ArgumentException("Tệp video trống", nameof(videoFile));

            // Validate video file type
            if (!IsValidVideoFile(videoFile))
                throw new ArgumentException("Loại tệp video không hợp lệ", nameof(videoFile));

            var rootFolderName = "video_uploads";
            var targetRoot = Path.Combine(_environment.ContentRootPath, rootFolderName);
            if (!Directory.Exists(targetRoot)) Directory.CreateDirectory(targetRoot);

            var userFolder = Path.Combine(targetRoot, ownerUserId);
            if (!Directory.Exists(userFolder)) Directory.CreateDirectory(userFolder);

            var uniqueName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{Path.GetExtension(videoFile.FileName)}";
            var storagePath = Path.Combine(userFolder, uniqueName);
            string? relativePath = null;
            IDbContextTransaction? transaction = null;

            try
            {
                using (var stream = new FileStream(storagePath, FileMode.Create))
                {
                    await videoFile.CopyToAsync(stream, cancellationToken);
                }

                relativePath = Path.GetRelativePath(_environment.ContentRootPath, storagePath).Replace('\\', '/');

                transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                var video = new Mst_Video
                {
                    Title = title,
                    Description = description ?? string.Empty,
                    OriginalFileName = videoFile.FileName,
                    FileName = uniqueName,
                    StoragePath = relativePath,
                    ContentType = videoFile.ContentType ?? "video/mp4",
                    SizeBytes = videoFile.Length,
                    OwnerUserId = ownerUserId,
                    IsPrivate = true,
                    Status = Mst_Video.VideoStatus.Processing,
                    CreateBy = ownerUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };

                await _videoRepository.AddAsync(video, cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                // Start background processing only after commit
                _ = Task.Run(async () => await ProcessVideoAsync(video.VideoId, cancellationToken), cancellationToken);

                return video;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải video lên. Đang hoàn tác và xóa tệp đã lưu nếu có.");
                if (transaction != null)
                {
                    try { await transaction.RollbackAsync(cancellationToken); } catch { }
                }
                // Delete physical file if created
                try
                {
                    if (!string.IsNullOrEmpty(storagePath) && File.Exists(storagePath))
                    {
                        File.Delete(storagePath);
                    }
                }
                catch (Exception fileEx)
                {
                    _logger.LogWarning(fileEx, "Không thể xóa tệp video trong quá trình hoàn tác: {Path}", storagePath);
                }

                throw;
            }
        }

        public async Task<Mst_Video> UploadVideoToBunnyAsync(IFormFile videoFile, string ownerUserId, string title, string? description = null, CancellationToken cancellationToken = default)
        {
            if (videoFile == null || videoFile.Length == 0) 
                throw new ArgumentException("Tệp video trống", nameof(videoFile));

            // Validate video file type
            if (!IsValidVideoFile(videoFile))
                throw new ArgumentException("Loại tệp video không hợp lệ", nameof(videoFile));

            IDbContextTransaction? transaction = null;

            try
            {
                // Upload to Bunny.net
                var bunnyVideoInfo = await _bunnyService.UploadVideoAsync(videoFile, title, description, cancellationToken);

                transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                var video = new Mst_Video
                {
                    Title = title,
                    Description = description ?? string.Empty,
                    OriginalFileName = videoFile.FileName,
                    FileName = $"{bunnyVideoInfo.VideoId}.mp4", // Use Bunny video ID as filename
                    StoragePath = bunnyVideoInfo.PlayerUrl, // Store the CDN URL as storage path
                    ThumbnailPath = bunnyVideoInfo.ThumbnailUrl,
                    ContentType = videoFile.ContentType ?? "video/mp4",
                    SizeBytes = videoFile.Length,
                    DurationSeconds = bunnyVideoInfo.DurationSeconds,
                    Width = bunnyVideoInfo.Width,
                    Height = bunnyVideoInfo.Height,
                    OwnerUserId = ownerUserId,
                    IsPrivate = true,
                    Status = bunnyVideoInfo.Status,
                    Source = Mst_Video.VideoSource.External, // Mark as external source
                    BunnyVideoId = bunnyVideoInfo.VideoId,
                    PlayerUrl = bunnyVideoInfo.PlayerUrl,
                    EmbedUrl = bunnyVideoInfo.EmbedUrl,
                    ThumbnailUrl = bunnyVideoInfo.ThumbnailUrl,
                    CreateBy = ownerUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };

                await _videoRepository.AddAsync(video, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return video;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải video lên Bunny.net");
                if (transaction != null)
                {
                    try { await transaction.RollbackAsync(cancellationToken); } catch { }
                }
                throw;
            }
        }

        public async Task<Mst_Video?> GetVideoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default)
        {
            var video = await _videoRepository.GetByIdAsync(videoId, cancellationToken);
            if (video == null) return null;

            // Check if user has permission to view this video
            if (!await HasVideoPermissionAsync(videoId, requesterUserId, Vid_VideoPermission.VideoPermissionType.View, cancellationToken))
            {
                return null;
            }

            return video;
        }
        public async Task<bool> DeleteVideoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default)
        {
            var video = await _videoRepository.GetByIdWithTrackingAsync(videoId, cancellationToken);
            if (video == null) return false;

            // Check if user has permission to delete this video
            if (video.OwnerUserId != requesterUserId && 
                !await HasVideoPermissionAsync(videoId, requesterUserId, Vid_VideoPermission.VideoPermissionType.Delete, cancellationToken))
            {
                return false;
            }

            video.FlagActive = false;
            video.LogUpdBy = requesterUserId;
            video.LogUpdDTime = DateTime.UtcNow;
            await _videoRepository.SaveChangesAsync(cancellationToken);

            // Delete physical files
            try
            {
                var absolutePath = Path.Combine(_environment.ContentRootPath, video.StoragePath);
                if (File.Exists(absolutePath)) File.Delete(absolutePath);

                if (!string.IsNullOrEmpty(video.ThumbnailPath))
                {
                    var thumbnailPath = Path.Combine(_environment.ContentRootPath, video.ThumbnailPath);
                    if (File.Exists(thumbnailPath)) File.Delete(thumbnailPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa tệp video cho video {VideoId}", videoId);
            }

            return true;
        }

        public async Task<List<Mst_Video>> GetUserVideosAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _videoRepository.GetByOwnerIdAsync(userId, cancellationToken);
        }

        public async Task<bool> UpdateVideoAsync(Mst_Video video, CancellationToken cancellationToken = default)
        {
            try
            {
                await _videoRepository.UpdateAsync(video, cancellationToken);
                await _videoRepository.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật video {VideoId}", video.VideoId);
                return false;
            }
        }

        public async Task<bool> ProcessVideoAsync(long videoId, CancellationToken cancellationToken = default)
        {
            var video = await _videoRepository.GetByIdWithTrackingAsync(videoId, cancellationToken);
            if (video == null) return false;

            try
            {
                var absolutePath = Path.Combine(_environment.ContentRootPath, video.StoragePath);
                if (!File.Exists(absolutePath)) return false;

                // Get video info using FFmpeg
                var videoInfo = await GetVideoInfoWithFFmpegAsync(absolutePath);
                if (videoInfo != null)
                {
                    video.DurationSeconds = videoInfo.DurationSeconds;
                    video.Width = videoInfo.Width;
                    video.Height = videoInfo.Height;
                    video.VideoCodec = videoInfo.VideoCodec;
                    video.AudioCodec = videoInfo.AudioCodec;
                    video.Bitrate = videoInfo.Bitrate;
                }

                // Generate thumbnail
                var thumbnailPath = await GenerateThumbnailAsync(videoId, cancellationToken);
                if (!string.IsNullOrEmpty(thumbnailPath))
                {
                    video.ThumbnailPath = thumbnailPath;
                }

                video.Status = Mst_Video.VideoStatus.Ready;
                video.ProcessedAt = DateTime.UtcNow;
                await _videoRepository.UpdateAsync(video, cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xử lý video {VideoId}", videoId);
                video.Status = Mst_Video.VideoStatus.Failed;
                video.ProcessingError = ex.Message;
                await _videoRepository.UpdateAsync(video, cancellationToken);
                return false;
            }
        }

        public async Task<string> GenerateThumbnailAsync(long videoId, CancellationToken cancellationToken = default)
        {
            var video = await _videoRepository.GetByIdWithTrackingAsync(videoId, cancellationToken);
            if (video == null) return string.Empty;

            var absolutePath = Path.Combine(_environment.ContentRootPath, video.StoragePath);
            if (!File.Exists(absolutePath)) return string.Empty;

            var thumbnailDir = Path.Combine(Path.GetDirectoryName(absolutePath)!, "thumbnails");
            if (!Directory.Exists(thumbnailDir)) Directory.CreateDirectory(thumbnailDir);

            var thumbnailPath = Path.Combine(thumbnailDir, $"{Path.GetFileNameWithoutExtension(video.FileName)}_thumb.jpg");
            var relativeThumbnailPath = Path.GetRelativePath(_environment.ContentRootPath, thumbnailPath).Replace('\\', '/');

            try
            {
                var ffmpegArgs = $"-i \"{absolutePath}\" -ss 00:00:01 -vframes 1 -q:v 2 \"{thumbnailPath}\"";
                await RunFFmpegAsync(ffmpegArgs, cancellationToken);

                if (File.Exists(thumbnailPath))
                {
                    return relativeThumbnailPath;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo thumbnail cho video {VideoId}", videoId);
            }

            return string.Empty;
        }

        public async Task<Mst_Video?> GetVideoInfoAsync(long videoId, CancellationToken cancellationToken = default)
        {
            return await _videoRepository.GetByIdAsync(videoId, cancellationToken);
        }

        public async Task<Stream?> GetVideoStreamAsync(long videoId, string requesterUserId, long? startByte = null, long? endByte = null, CancellationToken cancellationToken = default)
        {
            var video = await GetVideoAsync(videoId, requesterUserId, cancellationToken);
            if (video == null) return null;

            var absolutePath = Path.Combine(_environment.ContentRootPath, video.StoragePath);
            if (!File.Exists(absolutePath)) return null;

            var fileStream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            
            if (startByte.HasValue && endByte.HasValue)
            {
                fileStream.Seek(startByte.Value, SeekOrigin.Begin);
                var length = endByte.Value - startByte.Value + 1;
                return new PartialStream(fileStream, length);
            }

            return fileStream;
        }

        public async Task<(long ContentLength, string ContentType, DateTime LastModified)> GetVideoStreamInfoAsync(long videoId, string requesterUserId, CancellationToken cancellationToken = default)
        {
            var video = await GetVideoAsync(videoId, requesterUserId, cancellationToken);
            if (video == null) throw new FileNotFoundException("Không tìm thấy video hoặc bị từ chối truy cập");

            var absolutePath = Path.Combine(_environment.ContentRootPath, video.StoragePath);
            if (!File.Exists(absolutePath)) throw new FileNotFoundException("Không tìm thấy tệp video");

            var fileInfo = new FileInfo(absolutePath);
            return (fileInfo.Length, video.ContentType, fileInfo.LastWriteTime);
        }

        public async Task<bool> GrantVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, DateTime? expiresAt = null, string? notes = null, CancellationToken cancellationToken = default)
        {
            var existingPermission = await _permissionRepository.GetPermissionAsync(videoId, userId, permissionType, cancellationToken);

            if (existingPermission != null)
            {
                existingPermission.ExpiresAt = expiresAt;
                existingPermission.Notes = notes;
                existingPermission.LogUpdDTime = DateTime.UtcNow;
                await _permissionRepository.UpdateAsync(existingPermission, cancellationToken);
            }
            else
            {
                var permission = new Vid_VideoPermission
                {
                    VideoId = videoId,
                    UserId = userId,
                    PermissionType = permissionType,
                    ExpiresAt = expiresAt,
                    Notes = notes,
                    CreateBy = "system",
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };
                await _permissionRepository.AddAsync(permission, cancellationToken);
            }

            return true;
        }

        public async Task<bool> RevokeVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default)
        {
            var permission = await _permissionRepository.GetPermissionAsync(videoId, userId, permissionType, cancellationToken);
            if (permission == null) return false;

            permission.FlagActive = false;
            permission.LogUpdDTime = DateTime.UtcNow;
            await _permissionRepository.UpdateAsync(permission, cancellationToken);

            return true;
        }

        public async Task<bool> HasVideoPermissionAsync(long videoId, string userId, Vid_VideoPermission.VideoPermissionType permissionType, CancellationToken cancellationToken = default)
        {
            // Owner always has all permissions
            var video = await _videoRepository.GetByIdAsync(videoId, cancellationToken);
            // If user is manager and moderator, they have all permissions
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && (await _userManager.GetRolesAsync(user)).Contains("Manager") || (await _userManager.GetRolesAsync(user)).Contains("Moderator")) return true;
            if (video?.OwnerUserId == userId) return true;
            if (await _permissionRepository.GetPermissionAsync(videoId, userId, permissionType, cancellationToken) != null) return true;
            return false;
        }

        public async Task<List<Vid_VideoPermission>> GetVideoPermissionsAsync(long videoId, CancellationToken cancellationToken = default)
        {
            return await _permissionRepository.GetVideoPermissionsAsync(videoId, cancellationToken);
        }

        public async Task<List<Mst_Video>> GetAccessibleVideosAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _videoRepository.GetAccessibleVideosAsync(userId, cancellationToken);
        }


        private bool IsValidVideoFile(IFormFile file)
        {
            var allowedTypes = new[] { "video/mp4", "video/avi", "video/mov", "video/wmv", "video/flv", "video/webm" };
            return allowedTypes.Contains(file.ContentType?.ToLower());
        }

        private async Task<VideoInfo?> GetVideoInfoWithFFmpegAsync(string filePath)
        {
            try
            {
                var ffmpegArgs = $"-i \"{filePath}\" -f null -";
                var output = await RunFFmpegAsync(ffmpegArgs, CancellationToken.None);
                
                // Parse FFmpeg output to extract video information
                // This is a simplified version - in production, you'd want more robust parsing
                return new VideoInfo
                {
                    DurationSeconds = 0, // Parse from output
                    Width = 1920, // Parse from output
                    Height = 1080, // Parse from output
                    VideoCodec = "h264", // Parse from output
                    AudioCodec = "aac", // Parse from output
                    Bitrate = 0 // Parse from output
                };
            }
            catch
            {
                return null;
            }
        }

        private async Task<string> RunFFmpegAsync(string arguments, CancellationToken cancellationToken)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode != 0)
            {
                throw new Exception($"FFmpeg thất bại: {error}");
            }

            return output;
        }

        public async Task<Mst_Video?> GetByBunnyIdAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            var video = await _videoRepository.GetByBunnyIdAsync(bunnyVideoId, cancellationToken);
            if (video == null) return null;

            return video;
        }
    }
}
