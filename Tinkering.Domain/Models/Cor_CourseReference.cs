using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Model để lưu danh sách tài liệu tham khảo cho từng khóa học
    /// </summary>
    public class Cor_CourseReference : IBaseModel
    {
        [Key]
        public long ReferenceID { get; set; }

        /// <summary>
        /// Foreign Key to Mst_Course
        /// </summary>
        [Required]
        public long CourseID { get; set; }

        /// <summary>
        /// Foreign Key to Sys_File
        /// </summary>
        [Required]
        public long FileId { get; set; }

        /// <summary>
        /// Tên hiển thị của tài liệu tham khảo
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả ngắn về tài liệu
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// Thứ tự hiển thị
        /// </summary>
        public int OrderIdx { get; set; } = 0;

        /// <summary>
        /// Navigation property to Course
        /// </summary>
        [ForeignKey(nameof(CourseID))]
        public virtual Mst_Course? Course { get; set; }

        /// <summary>
        /// Navigation property to File
        /// </summary>
        [ForeignKey(nameof(FileId))]
        public virtual Sys_File? File { get; set; }

        // Audit fields from IBaseModel
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}

