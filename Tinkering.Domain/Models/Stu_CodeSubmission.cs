using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Stores a student's code submission attempt and its execution/evaluation outcome.
    /// </summary>
    public class Stu_CodeSubmission : IBaseModel
    {
        [Key]
        public long CodeSubmissionId { get; set; }

        [ForeignKey(nameof(LessonPartCode))]
        public long LessonPartCodeId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        /// <summary>
        /// Programming language used for the submission (e.g., c, cpp, java, python).
        /// </summary>
        [Key]
        public string Language { get; set; } = string.Empty;

        /// <summary>
        /// The raw source code submitted by the student.
        /// </summary>
        public string SourceCode { get; set; } = string.Empty;
        public string? Stderr { get; set; }
        public string? Stdout { get; set; }
        public string? CompileOutput { get; set; }
        /// <summary>
        /// Process exit code returned by the judge/runtime.
        /// </summary>
        public int ExitCode { get; set; }
        /// <summary>
        /// Total execution time in milliseconds.
        /// </summary>
        public int ExecutionTimeMs { get; set; }
        /// <summary>
        /// Peak memory usage in kilobytes.
        /// </summary>
        public int MemoryKb { get; set; }
        /// <summary>
        /// Indicates whether the submission passed all required tests.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Token returned by Judge0 API for tracking submission status.
        /// </summary>
        [StringLength(100)]
        public string? Judge0Token { get; set; }

        // Navigation
        public virtual Cor_LessonPartCode? LessonPartCode { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


