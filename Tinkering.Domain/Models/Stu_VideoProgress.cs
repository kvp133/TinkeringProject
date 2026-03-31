using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Tracks a student's watch progress for a specific lesson-part video.
    /// </summary>
    public class Stu_VideoProgress : IBaseModel
    {
        [Key]
        public long VideoProgressId { get; set; }

        [ForeignKey(nameof(LessonPartVideo))]
        public long LessonPartVideoId { get; set; }

        [Required]
        [StringLength(100)]
        /// <summary>
        /// ID of the student (from Sys_User) who watched the video.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Current playback position in seconds.
        /// </summary>
        public int PositionSeconds { get; set; }
        /// <summary>
        /// Total duration of the video in seconds.
        /// </summary>
        public int DurationSeconds { get; set; }
        /// <summary>
        /// Whether the student has completed watching this video (per policy).
        /// </summary>
        public bool Completed { get; set; }

        // Navigation
        public virtual Cor_LessonPartVideo? LessonPartVideo { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


