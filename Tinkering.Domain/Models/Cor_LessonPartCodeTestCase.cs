using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartCodeTestCase : IBaseModel
    {
        [Key]
        public long TestCaseId { get; set; }

        [ForeignKey(nameof(LessonPart))]
        public long LessonPartId { get; set; }
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }

        // Navigation
        public virtual Cor_LessonPart? LessonPart { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


