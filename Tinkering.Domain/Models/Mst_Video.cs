using System;

namespace Tinkering.Domain.Models
{
    public class Mst_Video : IBaseModel
    {
        public long VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string StoragePath { get; set; } = string.Empty;
        public string ThumbnailPath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public int DurationSeconds { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string VideoCodec { get; set; } = string.Empty;
        public string AudioCodec { get; set; } = string.Empty;
        public double Bitrate { get; set; }
        public string OwnerUserId { get; set; } = string.Empty;
        public bool IsPrivate { get; set; } = true;
        public VideoStatus Status { get; set; } = VideoStatus.Processing;
        public string? ProcessingError { get; set; }
        public DateTime? ProcessedAt { get; set; }

        public VideoSource Source { get; set; } = VideoSource.Local;

        // Bunny.net integration fields
        public string? BunnyVideoId { get; set; }
        public string? PlayerUrl { get; set; }
        public string? EmbedUrl { get; set; }
        public string? ThumbnailUrl { get; set; }

        // Navigation properties
        public virtual ICollection<Vid_VideoPermission> VideoPermissions { get; set; } = new List<Vid_VideoPermission>();

        // Audit fields from IBaseModel
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;

        public enum VideoStatus
        {
            Processing = 0,
            Ready = 1,
            Failed = 2
        }

        public enum VideoSource
        {
            Local = 0,
            External = 1
        }
    }
}
