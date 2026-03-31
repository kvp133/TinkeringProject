using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartCode : IBaseModel
    {
        [Key]
        public long LessonPartCodeId { get; set; }

        [ForeignKey(nameof(LessonPart))]
        public long LessonPartId { get; set; }
        public string Description { get; set; } = string.Empty;
        [Key]
        public string LanguageCode { get; set; } = string.Empty; // e.g., c, cpp, java, python
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; } = 2000;
        public int MemoryLimitMb { get; set; } = 256;

        // Navigation
        public virtual Cor_LessonPart? LessonPart { get; set; }
        public virtual Mst_Language? Language { get; set; }
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


