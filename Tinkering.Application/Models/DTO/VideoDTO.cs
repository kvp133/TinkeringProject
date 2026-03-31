using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class UploadVideoRequest
    {
        public IFormFile VideoFile { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class GrantVideoPermissionRequest
    {
        public string UserId { get; set; } = string.Empty;
        public VideoPermissionTypeDto PermissionType { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? Notes { get; set; }
    }

    public class VideoResponse
    {
        public long VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public int DurationSeconds { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string VideoCodec { get; set; } = string.Empty;
        public string AudioCodec { get; set; } = string.Empty;
        public double Bitrate { get; set; }
        public string OwnerUserId { get; set; } = string.Empty;
        public bool IsPrivate { get; set; }
        public VideoStatusDto Status { get; set; }
        public string? ProcessingError { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime CreateDTime { get; set; }
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string StreamUrl { get; set; } = string.Empty;
        
        public VideoSourceDto Source { get; set; }
        
        // Bunny.net integration fields
        public string? BunnyVideoId { get; set; }
        public string? PlayerUrl { get; set; }
        public string? EmbedUrl { get; set; }
    }

    public class VideoPermissionResponse
    {
        public long VideoPermissionId { get; set; }
        public long VideoId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public VideoPermissionTypeDto PermissionType { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? Notes { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public bool FlagActive { get; set; }
    }

    public enum VideoStatusDto
    {
        Processing = 0,
        Ready = 1,
        Failed = 2
    }

    public enum VideoPermissionTypeDto
    {
        View = 1,
        Download = 2,
        Edit = 3,
        Delete = 4
    }

    public enum VideoSourceDto
    {
        Local = 0,
        External = 1
    }

    /// <summary>
    /// Internal video metadata extracted during processing
    /// </summary>
    internal class VideoInfo
    {
        public int DurationSeconds { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string VideoCodec { get; set; } = string.Empty;
        public string AudioCodec { get; set; } = string.Empty;
        public double Bitrate { get; set; }
    }

    /// <summary>
    /// A stream wrapper that limits reading to a specific length
    /// </summary>
    public class PartialStream : Stream
    {
        private readonly Stream _baseStream;
        private readonly long _length;
        private long _position;

        public PartialStream(Stream baseStream, long length)
        {
            _baseStream = baseStream;
            _length = length;
        }

        public override bool CanRead => _baseStream.CanRead;
        public override bool CanSeek => _baseStream.CanSeek;
        public override bool CanWrite => false;
        public override long Length => _length;
        public override long Position { get => _position; set => _position = value; }

        public override void Flush() => _baseStream.Flush();
        public override long Seek(long offset, SeekOrigin origin) => _baseStream.Seek(offset, origin);
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override int Read(byte[] buffer, int offset, int count)
        {
            var remaining = _length - _position;
            if (remaining <= 0) return 0;

            var bytesToRead = (int)Math.Min(count, remaining);
            var bytesRead = _baseStream.Read(buffer, offset, bytesToRead);
            _position += bytesRead;
            return bytesRead;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _baseStream?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
