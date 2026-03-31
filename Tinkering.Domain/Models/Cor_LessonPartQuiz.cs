using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPartQuiz : IBaseModel
    {
        [Key]
        public long LessonPartQuizId { get; set; }

        [ForeignKey(nameof(LessonPart))]
        public long LessonPartId { get; set; }

        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public int OrderIdx { get; set; }
        // Navigation
        public virtual Cor_LessonPart? LessonPart { get; set; }
        public virtual ICollection<Cor_LessonPartQuizOption> Options { get; set; } = new List<Cor_LessonPartQuizOption>();

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


