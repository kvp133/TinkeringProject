using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class BunnyVideoInfo
    {
        public string VideoId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PlayerUrl { get; set; } = string.Empty;
        public string EmbedUrl { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public int DurationSeconds { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Mst_Video.VideoStatus Status { get; set; }
    }

    public class BunnyPlayerInfo
    {
        public string PlayerUrl { get; set; } = string.Empty;
        public string EmbedUrl { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public bool IsReady { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class BunnyHeatmapData
    {
        public List<BunnyHeatmapPoint> Heatmap { get; set; } = new List<BunnyHeatmapPoint>();
        public int TotalViews { get; set; }
    }

    public class BunnyHeatmapPoint
    {
        public int Time { get; set; }
        public int Views { get; set; }
    }

    public class BunnyTokenResponse
    {
        public string BunnyVideoId { get; set; } = string.Empty;
        public string EmbedUrl { get; set; } = string.Empty;
        public string PlayerUrl { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class BunnyWebhookPayload
    {
        public int VideoLibraryId { get; set; }
        public string VideoGuid { get; set; } = string.Empty;
        public int Status { get; set; }
    }
}
