using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Certificate issued to a learner after completing a course.
    /// </summary>
    public class Stu_CourseCertificate : IBaseModel
    {
        [Key]
        public long CertificateId { get; set; }

        /// <summary>
        /// Foreign Key to Sys_User (ApplicationUser).
        /// </summary>
        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Foreign Key to Mst_Course.
        /// </summary>
        [Required]
        public long CourseID { get; set; }

        /// <summary>
        /// Human readable certificate code (can be shown on the certificate).
        /// </summary>
        [Required]
        [StringLength(64)]
        public string CertificateCode { get; set; } = string.Empty;

        /// <summary>
        /// Optional URL to download/view the certificate file.
        /// </summary>
        [StringLength(512)]
        public string? CertificateUrl { get; set; }

        /// <summary>
        /// Date when the certificate was issued.
        /// </summary>
        public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Navigation to the related course.
        /// </summary>
        [ForeignKey(nameof(CourseID))]
        public virtual Mst_Course? Course { get; set; }

        // Audit fields from IBaseModel
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


