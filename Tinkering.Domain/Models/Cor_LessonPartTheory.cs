using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartTheory : IBaseModel
    {
        [Key]
        public long LessonPartTheoryId { get; set; }

        [ForeignKey(nameof(LessonPart))]
        public long LessonPartId { get; set; }

        public string Title { get; set; } = string.Empty;
        public long FileId { get; set; }
        public string ContentHtml { get; set; } = string.Empty;

        // Navigation
        public virtual Cor_LessonPart? LessonPart { get; set; }
        public virtual Sys_File? File { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


