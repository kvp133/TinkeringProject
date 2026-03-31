using Microsoft.AspNetCore.Http;
using System.Threading;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Interfaces
{
    public interface IBunnyService
    {
        Task<BunnyVideoInfo> UploadVideoAsync(IFormFile videoFile, string title, string? description = null, CancellationToken cancellationToken = default);
        Task<BunnyPlayerInfo> GetPlayerInfoAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<bool> DeleteVideoAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<string?> GetThumbnailUrlAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<BunnyHeatmapData?> GetVideoHeatmapAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<BunnyVideoInfo?> GetVideoInfoAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        Task<BunnyVideoDetails?> GetVideoDetailsAsync(string bunnyVideoId, CancellationToken cancellationToken = default);
        // Token-based access methods
        string GenerateSignedUrl(string bunnyVideoId, int expirationMinutes = 60);
        string GenerateSignedPlayerUrl(string bunnyVideoId, int expirationMinutes = 60);
        bool ValidateToken(string token, string bunnyVideoId, long expires, string? urlPath = null, string? userIp = null, string? queryParameters = null);

    }
}
