using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Junction table mapping Users to Courses with audit fields.
    /// Represents a user's enrollment/association to a course.
    /// </summary>
    public class Stu_CourseEnrollment : IBaseModel
    {
        [Key]
        public long EnrollmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public long CourseID { get; set; }

		// Optional metadata
		public bool IsFavorite { get; set; }

        // Navigation
        public virtual Mst_Course? Course { get; set; }

        // Audit fields
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


