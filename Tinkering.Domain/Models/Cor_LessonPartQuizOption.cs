using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartQuizOption : IBaseModel
    {
        [Key]
        public long OptionId { get; set; }

        [ForeignKey(nameof(Quiz))]
        public long LessonPartQuizId { get; set; }

        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }

        // Navigation
        public virtual Cor_LessonPartQuiz? Quiz { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


