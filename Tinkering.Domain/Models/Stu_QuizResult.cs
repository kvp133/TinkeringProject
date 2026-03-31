using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Captures a student's quiz attempt result for a lesson-part quiz.
    /// </summary>
    public class Stu_QuizResult : IBaseModel
    {
        [Key]
        public long QuizResultId { get; set; }

        [ForeignKey(nameof(Quiz))]
        public long LessonPartQuizId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Attempt sequence number for the user on this quiz (1-based).
        /// </summary>
        public int AttemptNumber { get; set; } = 1;

        /// <summary>
        /// Whether the submission is fully correct according to the quiz rules.
        /// </summary>
        public bool IsCorrect { get; set; }
        /// <summary>
        /// Count of correct options for this quiz at time of submission.
        /// </summary>
        public int TotalCorrectOptions { get; set; }
        /// <summary>
        /// Count of options selected by the student in this attempt.
        /// </summary>
        public int TotalSelectedOptions { get; set; }
        

        // Navigation
        public virtual Cor_LessonPartQuiz? Quiz { get; set; }
        public virtual ICollection<Stu_QuizResultOption> SelectedOptions { get; set; } = new List<Stu_QuizResultOption>();

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


