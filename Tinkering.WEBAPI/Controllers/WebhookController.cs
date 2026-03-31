using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using System.Text.Json;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly IBunnyService _bunnyService;
        private readonly IVideoService _videoService;
        private readonly IPayOrderService _payOrderService;
        private readonly ILogger<WebhookController> _logger;

        public WebhookController(
            IBunnyService bunnyService, 
            IVideoService videoService, 
            IPayOrderService payOrderService,
            ILogger<WebhookController> logger)
        {
            _bunnyService = bunnyService;
            _videoService = videoService;
            _payOrderService = payOrderService;
            _logger = logger;
        }

        /// <summary>
        /// Webhook endpoint for Bunny.net video processing status updates
        /// </summary>
        [HttpPost("bunny/video-status")]
        public async Task<IActionResult> BunnyVideoStatusWebhook([FromBody] BunnyWebhookPayload payload)
        {
            try
            {
                _logger.LogInformation("Received Bunny.net webhook for video {VideoGuid} with status {Status}", 
                    payload.VideoGuid, payload.Status);

                // Validate webhook payload
                if (string.IsNullOrEmpty(payload.VideoGuid))
                {
                    _logger.LogWarning("Invalid webhook payload: missing VideoGuid");
                    return BadRequest("Missing VideoGuid");
                }

                // Find video in database by BunnyVideoId
                var video = await _videoService.GetByBunnyIdAsync(payload.VideoGuid, CancellationToken.None);

                if (video == null)
                {
                    _logger.LogWarning("Video not found in database for BunnyVideoId {VideoGuid}", payload.VideoGuid);
                    return NotFound("Video not found");
                }
                BunnyVideoDetails? videoDetails = null;
                if (video.Status == Mst_Video.VideoStatus.Ready)
                {
                    // Xử lý gọi lại hàm GetVideoDetailsAsync để lấy thông tin video mới nhất
                    videoDetails = await _bunnyService.GetVideoDetailsAsync(payload.VideoGuid, CancellationToken.None);
                }
                

                // Update video status based on Bunny.net status code
                // Bunny.net status codes: 
                // 0=Created, 1=Uploaded, 2=Processing, 3=Transcoding, 4=Finished, 
                // 5=Error, 6=UploadFailed, 7=JitSegmenting, 8=JitPlaylistsCreated
                var newStatus = payload.Status switch
                {
                    0 => Mst_Video.VideoStatus.Processing,      // Created -> Processing
                    1 => Mst_Video.VideoStatus.Processing,      // Uploaded -> Processing
                    2 => Mst_Video.VideoStatus.Processing,      // Processing -> Processing
                    3 => Mst_Video.VideoStatus.Processing,      // Transcoding -> Processing
                    4 => Mst_Video.VideoStatus.Ready,           // Finished -> Ready
                    5 => Mst_Video.VideoStatus.Failed,          // Error -> Failed
                    6 => Mst_Video.VideoStatus.Failed,          // UploadFailed -> Failed
                    7 => Mst_Video.VideoStatus.Processing,      // JitSegmenting -> Processing
                    8 => Mst_Video.VideoStatus.Processing,      // JitPlaylistsCreated -> Processing
                    _ => Mst_Video.VideoStatus.Processing        // Default -> Processing
                };

                // Update video in database
                video.Status = newStatus;
                video.ProcessedAt = DateTime.UtcNow;
                video.ProcessingError = newStatus == Mst_Video.VideoStatus.Failed ? "Video processing failed" : null;
                video.DurationSeconds = int.Parse(videoDetails?.length ?? "0");
                video.Width = int.Parse(videoDetails?.Width ?? "0");
                video.Height = int.Parse(videoDetails?.Height ?? "0");

                // If video is ready, get updated video info from Bunny.net
                if (newStatus == Mst_Video.VideoStatus.Ready)
                {
                    var bunnyVideoInfo = await _bunnyService.GetVideoInfoAsync(payload.VideoGuid);
                    if (bunnyVideoInfo != null)
                    {
                        video.DurationSeconds = bunnyVideoInfo.DurationSeconds;
                        video.Width = bunnyVideoInfo.Width;
                        video.Height = bunnyVideoInfo.Height;
                        video.PlayerUrl = bunnyVideoInfo.PlayerUrl;
                        video.EmbedUrl = bunnyVideoInfo.EmbedUrl;
                        video.ThumbnailUrl = bunnyVideoInfo.ThumbnailUrl;
                    }
                }

                // Save changes to database
                var updateResult = await _videoService.UpdateVideoAsync(video, CancellationToken.None);
                if (!updateResult)
                {
                    _logger.LogError("Failed to update video {VideoGuid} in database", payload.VideoGuid);
                    return StatusCode(500, "Failed to update video");
                }

                _logger.LogInformation("Updated video {VideoGuid} status to {Status}", payload.VideoGuid, newStatus);

                return Ok(new { message = "Webhook processed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Bunny.net webhook for video {VideoGuid}", payload?.VideoGuid);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Webhook endpoint for Bunny.net video deletion notifications
        /// </summary>
        [HttpPost("bunny/video-deleted")]
        public async Task<IActionResult> BunnyVideoDeletedWebhook([FromBody] BunnyWebhookPayload payload)
        {
            try
            {
                _logger.LogInformation("Received Bunny.net deletion webhook for video {VideoGuid}", payload.VideoGuid);

                if (string.IsNullOrEmpty(payload.VideoGuid))
                {
                    return BadRequest("Missing VideoGuid");
                }

                // Find and update video in database
                var videos = await _videoService.GetAccessibleVideosAsync("system", CancellationToken.None);
                var video = videos.FirstOrDefault(v => v.BunnyVideoId == payload.VideoGuid);

                if (video != null)
                {
                    // Mark video as deleted or inactive
                    video.FlagActive = false;
                    video.Status = Mst_Video.VideoStatus.Failed;
                    video.ProcessingError = "Video deleted from Bunny.net";
                    
                    // Save changes to database
                    var updateResult = await _videoService.UpdateVideoAsync(video, CancellationToken.None);
                    if (updateResult)
                    {
                        _logger.LogInformation("Marked video {VideoGuid} as deleted", payload.VideoGuid);
                    }
                    else
                    {
                        _logger.LogError("Failed to update video {VideoGuid} as deleted", payload.VideoGuid);
                    }
                }

                return Ok(new { message = "Deletion webhook processed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Bunny.net deletion webhook for video {VideoGuid}", payload?.VideoGuid);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Webhook cho PayOS thuc hien update
        /// </summary>
        [HttpPost("payos/payment")]
        public async Task<IActionResult> PayOSPaymentWebhook([FromBody] PayOSWebhookRequest? request)
        {
            try
            {
                // Nếu không có body, trả về success để PayOS không retry
                if (request == null)
                {
                    _logger.LogWarning("Received PayOS webhook without body");
                    return Ok(new { message = "Webhook received (no body)" });
                }

                // Process webhook
                var result = await _payOrderService.ProcessWebhookAsync(request, request.signature, CancellationToken.None);
                
                if (result.IsSuccess)
                {
                    return Ok(new { message = "Webhook processed successfully" });
                }
                else
                {
                    return StatusCode(result.StatusCode, new { message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PayOS webhook for orderCode {OrderCode}", request?.data?.orderCode);
                return StatusCode(200, new { message = "Internal server error" });
            }
        }
    }
}
