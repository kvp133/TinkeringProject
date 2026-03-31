using System;

namespace Tinkering.Domain.Models
{
    public class Sys_File : IBaseModel
    {
        public long FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string StoragePath { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string OwnerUserId { get; set; } = string.Empty; // FK to Sys_User (ApplicationUser)
        public bool IsPrivate { get; set; } = true;
        public string? Description { get; set; }

        // Navigation
        public virtual Cor_LessonPartTheory? LessonPartTheory { get; set; }

        // Audit fields from IBaseModel
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


