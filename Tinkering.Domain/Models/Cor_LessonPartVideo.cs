using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartVideo : IBaseModel
    {
        [Key]
        public long LessonPartVideoId { get; set; }

        [ForeignKey(nameof(LessonPart))]
        public long LessonPartId { get; set; }

        [ForeignKey(nameof(Video))]
        public long VideoId { get; set; }

        public bool AllowSeek { get; set; } = true;
        public bool RequireCompleteWatch { get; set; } = false;

        // Navigation
        public virtual Cor_LessonPart? LessonPart { get; set; }
        public virtual Mst_Video? Video { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


