using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Stores a single option selected by the student for a specific quiz attempt.
    /// </summary>
    public class Stu_QuizResultOption : IBaseModel
    {
        [Key]
        public long QuizResultOptionId { get; set; }

        [ForeignKey(nameof(QuizResult))]
        public long QuizResultId { get; set; }

        [ForeignKey(nameof(Option))]
        public long OptionId { get; set; }

        /// <summary>
        /// Whether this option was correct at the time of submission.
        /// </summary>
        public bool IsCorrectAtSubmission { get; set; }

        // Navigation
        public virtual Stu_QuizResult? QuizResult { get; set; }
        public virtual Cor_LessonPartQuizOption? Option { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


