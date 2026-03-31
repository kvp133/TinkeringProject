using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Services;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using System.Net;
using Tinkering.Application.Interfaces;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VideoController : ControllerBase
    {
        private readonly IVideoService _videoService;
        private readonly IBunnyService _bunnyService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<VideoController> _logger;

        public VideoController(IVideoService videoService, IBunnyService bunnyService, ICurrentUserService currentUserService, ILogger<VideoController> logger)
        {
            _videoService = videoService;
            _bunnyService = bunnyService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(10737418240)] // 10GB limit for videos
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<VideoResponse>>> UploadVideo([FromForm] UploadVideoRequest request, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) 
                return Ok(ApiResponse<VideoResponse>.Unauthorized());

            if (request.VideoFile == null || request.VideoFile.Length == 0) 
                return Ok(ApiResponse<VideoResponse>.BadRequest("Video file is required"));

            try
            {
                var video = await _videoService.UploadVideoAsync(
                    request.VideoFile, 
                    userId, 
                    request.Title, 
                    request.Description, 
                    cancellationToken);

                var dto = MapVideoToResponse(video);
                return Ok(ApiResponse<VideoResponse>.Success(dto, "Video uploaded successfully", 201));
            }
            catch (ArgumentException ex)
            {
                return Ok(ApiResponse<VideoResponse>.BadRequest(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video for user {UserId}", userId);
                return Ok(ApiResponse<VideoResponse>.InternalServerError("Failed to upload video"));
            }
        }

        [HttpPost("upload-bunny")]
        [RequestSizeLimit(10737418240)] // 10GB limit for videos
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<VideoResponse>>> UploadVideoToBunny([FromForm] UploadVideoRequest request, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) 
                return Ok(ApiResponse<VideoResponse>.Unauthorized());

            if (request.VideoFile == null || request.VideoFile.Length == 0) 
                return Ok(ApiResponse<VideoResponse>.BadRequest("Video file is required"));

            try
            {
                var video = await _videoService.UploadVideoToBunnyAsync(
                    request.VideoFile, 
                    userId, 
                    request.Title, 
                    request.Description, 
                    cancellationToken);

                var dto = MapVideoToResponse(video);
                return Ok(ApiResponse<VideoResponse>.Success(dto, "Video uploaded to Bunny.net successfully", 201));
            }
            catch (ArgumentException ex)
            {
                return Ok(ApiResponse<VideoResponse>.BadRequest(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video to Bunny.net for user {UserId}", userId);
                return Ok(ApiResponse<VideoResponse>.InternalServerError("Failed to upload video to Bunny.net"));
            }
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResponse<VideoResponse>>> GetVideo([FromRoute] long id, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) 
                return Ok(ApiResponse<VideoResponse>.Unauthorized());

            var video = await _videoService.GetVideoAsync(id, userId, cancellationToken);
            if (video == null) 
                return Ok(ApiResponse<VideoResponse>.NotFound("Video not found or access denied"));

            var dto = MapVideoToResponse(video);
            return Ok(ApiResponse<VideoResponse>.Success(dto, "Video retrieved successfully"));
        }

        [HttpGet("bunny/{bunnyVideoId}")]
        public async Task<ActionResult<ApiResponse<BunnyVideoInfo>>> GetBunnyVideo([FromRoute] string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) 
                return Ok(ApiResponse<BunnyVideoInfo>.Unauthorized());

            if (string.IsNullOrEmpty(bunnyVideoId))
                return Ok(ApiResponse<BunnyVideoInfo>.BadRequest("Bunny video ID is required"));

            try
            {
                var videoInfo = await _bunnyService.GetVideoInfoAsync(bunnyVideoId, cancellationToken);
                
                if (videoInfo == null)
                    return Ok(ApiResponse<BunnyVideoInfo>.NotFound("Video not found in Bunny.net"));

                return Ok(ApiResponse<BunnyVideoInfo>.Success(videoInfo, "Video information retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Bunny.net video info for video {VideoId}", bunnyVideoId);
                return Ok(ApiResponse<BunnyVideoInfo>.InternalServerError("Failed to get video information"));
            }
        }

        [HttpPost("bunny/{bunnyVideoId}/token")]
        public ActionResult<ApiResponse<BunnyTokenResponse>> GenerateVideoToken(
            [FromRoute] string bunnyVideoId, 
            [FromQuery] int expirationMinutes = 60)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) 
                return Ok(ApiResponse<BunnyTokenResponse>.Unauthorized());

            if (string.IsNullOrEmpty(bunnyVideoId))
                return Ok(ApiResponse<BunnyTokenResponse>.BadRequest("Bunny video ID is required"));

            if (expirationMinutes <= 0 || expirationMinutes > 1440) // Max 24 hours
                return Ok(ApiResponse<BunnyTokenResponse>.BadRequest("Expiration minutes must be between 1 and 1440"));

            try
            {
                // Generate signed URLs
                var embedUrl = _bunnyService.GenerateSignedUrl(bunnyVideoId, expirationMinutes);
                var playerUrl = _bunnyService.GenerateSignedPlayerUrl(bunnyVideoId, expirationMinutes);

                var tokenResponse = new BunnyTokenResponse
                {
                    BunnyVideoId = bunnyVideoId,
                    EmbedUrl = embedUrl,
                    PlayerUrl = playerUrl,
                    ExpirationMinutes = expirationMinutes,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
                };

                return Ok(ApiResponse<BunnyTokenResponse>.Success(tokenResponse, "Video access token generated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Configuration error generating video token for video {VideoId}", bunnyVideoId);
                return Ok(ApiResponse<BunnyTokenResponse>.BadRequest(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating video token for video {VideoId}", bunnyVideoId);
                return Ok(ApiResponse<BunnyTokenResponse>.InternalServerError("Failed to generate video token"));
            }
        }


        [HttpGet("{id:long}/stream")]
        public async Task<IActionResult> StreamVideo([FromRoute] long id, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var rangeHeader = Request.Headers.Range.FirstOrDefault();
                long? startByte = null;
                long? endByte = null;

                if (!string.IsNullOrEmpty(rangeHeader))
                {
                    var range = ParseRangeHeader(rangeHeader);
                    startByte = range.Start;
                    endByte = range.End;
                }

                var streamInfo = await _videoService.GetVideoStreamInfoAsync(id, userId, cancellationToken);
                var videoStream = await _videoService.GetVideoStreamAsync(id, userId, startByte, endByte, cancellationToken);

                if (videoStream == null) return NotFound();

                var contentLength = endByte.HasValue && startByte.HasValue 
                    ? endByte.Value - startByte.Value + 1 
                    : streamInfo.ContentLength;

                Response.Headers["Accept-Ranges"] = "bytes";
                Response.Headers["Content-Length"] = contentLength.ToString();
                Response.Headers["Last-Modified"] = streamInfo.LastModified.ToString("R");

                if (startByte.HasValue && endByte.HasValue)
                {
                    Response.StatusCode = 206; // Partial Content
                    Response.Headers["Content-Range"] = $"bytes {startByte}-{endByte}/{streamInfo.ContentLength}";
                }

                return File(videoStream, streamInfo.ContentType, enableRangeProcessing: true);
            }
            catch (FileNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error streaming video {VideoId} for user {UserId}", id, userId);
                return StatusCode(500, "Internal server error");
            }
        }

        private (long? Start, long? End) ParseRangeHeader(string rangeHeader)
        {
            if (string.IsNullOrEmpty(rangeHeader) || !rangeHeader.StartsWith("bytes="))
                return (null, null);

            var range = rangeHeader.Substring(6);
            var parts = range.Split('-');

            if (parts.Length != 2) return (null, null);

            long? start = null;
            long? end = null;

            if (long.TryParse(parts[0], out var startValue))
                start = startValue;

            if (long.TryParse(parts[1], out var endValue))
                end = endValue;

            return (start, end);
        }

        private VideoResponse MapVideoToResponse(Mst_Video video)
        {
            var status = (VideoStatusDto)video.Status;
            var baseUrl = $"{Request.Scheme}://{Request.Host.ToUriComponent()}";
            
            // Determine thumbnail and stream URLs based on video source
            string thumbnailUrl;
            string streamUrl;
            
            if (video.Source == Mst_Video.VideoSource.External && !string.IsNullOrEmpty(video.ThumbnailUrl))
            {
                // External video (Bunny.net) - use CDN URLs
                thumbnailUrl = video.ThumbnailUrl;
                streamUrl = video.PlayerUrl ?? string.Empty;
            }
            else
            {
                // Local video - use API endpoints
                thumbnailUrl = string.IsNullOrEmpty(video.ThumbnailPath) ? string.Empty : $"{baseUrl}/api/Video/{video.VideoId}/thumbnail";
                streamUrl = $"{baseUrl}/api/Video/{video.VideoId}/stream";
            }
            
            return new VideoResponse
            {
                VideoId = video.VideoId,
                Title = video.Title,
                Description = video.Description,
                OriginalFileName = video.OriginalFileName,
                ContentType = video.ContentType,
                SizeBytes = video.SizeBytes,
                DurationSeconds = video.DurationSeconds,
                Width = video.Width,
                Height = video.Height,
                VideoCodec = video.VideoCodec,
                AudioCodec = video.AudioCodec,
                Bitrate = video.Bitrate,
                OwnerUserId = video.OwnerUserId,
                IsPrivate = video.IsPrivate,
                Status = status,
                ProcessingError = video.ProcessingError,
                ProcessedAt = video.ProcessedAt,
                CreateDTime = video.CreateDTime,
                ThumbnailUrl = thumbnailUrl,
                StreamUrl = streamUrl,
                Source = (VideoSourceDto)video.Source,
                BunnyVideoId = video.BunnyVideoId,
                PlayerUrl = video.PlayerUrl,
                EmbedUrl = video.EmbedUrl
            };
        }

        private VideoPermissionResponse MapPermissionToResponse(Vid_VideoPermission permission)
        {
            return new VideoPermissionResponse
            {
                VideoPermissionId = permission.VideoPermissionId,
                VideoId = permission.VideoId,
                UserId = permission.UserId,
                PermissionType = (VideoPermissionTypeDto)permission.PermissionType,
                ExpiresAt = permission.ExpiresAt,
                Notes = permission.Notes,
                CreateDTime = permission.CreateDTime,
                CreateBy = permission.CreateBy,
                LogUpdDTime = permission.LogUpdDTime,
                LogUpdBy = permission.LogUpdBy,
                FlagActive = permission.FlagActive
            };
        }
    }
}
