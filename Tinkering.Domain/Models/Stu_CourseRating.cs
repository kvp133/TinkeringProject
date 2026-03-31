using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Model để lưu đánh giá của người dùng cho khóa học
    /// </summary>
    public class Stu_CourseRating : IBaseModel
    {
        [Key]
        public long RatingId { get; set; }

        /// <summary>
        /// Foreign Key to Sys_User (ApplicationUser)
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Foreign Key to Mst_Course
        /// </summary>
        [Required]
        public long CourseID { get; set; }

        /// <summary>
        /// Số sao đánh giá (1-5)
        /// </summary>
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        /// <summary>
        /// Ngày đánh giá
        /// </summary>
        public DateTime RatingDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Số lượng người thấy review hữu ích
        /// </summary>
        public int HelpfulCount { get; set; } = 0;

        /// <summary>
        /// Navigation property to Course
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

