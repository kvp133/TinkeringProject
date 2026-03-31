using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Marks a student's completion status for a theory lesson-part.
    /// </summary>
    public class Stu_TheoryCompletion : IBaseModel
    {
        [Key]
        public long TheoryCompletionId { get; set; }

        [ForeignKey(nameof(LessonPartTheory))]
        public long LessonPartTheoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Indicates if the theory content was completed by the student.
        /// </summary>
        public bool IsCompleted { get; set; }
        

        // Navigation
        public virtual Cor_LessonPartTheory? LessonPartTheory { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


