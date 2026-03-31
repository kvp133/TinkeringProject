using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public class Mst_Course : IBaseModel
    {
        public long CourseID { get; set; }
        public string Slug { get; set; } = string.Empty; // Path url
        public string CourseTitle {get;set;} = string.Empty; // Course title
        public int StockPrice {get;set;} // Stock price
        public int SalePrice {get;set;} // Price when discount
        public string Summary {get;set;} = string.Empty; // Summary content course
        public string Description {get;set; } = string.Empty; // Description
        public int Duration {get;set;} // Duration course for learning
        public long CategoryID { get; set; } // Relationship with Mst_Category
        public long LevelID { get; set; } // Relationship with Mst_Level
        public virtual Mst_Category? Category { get; set; }
        public virtual Mst_Level? Level { get; set; }
        public string? LayoutType { get; set; } // Layout Type
        public double? Rating {get;set;} // Rating course
        public int? TotalStudent {get;set;} // Total student

        /// <summary>
        /// Draft - Teacher draft course
        /// Pending Review - Teacher submit course to review
        /// Approved - Staff approve course and publish
        /// Rejected - Staff reject course and enter reason
        /// Resubmitted - Teacher edit and submit again
        /// </summary>
        public enum CourseStatus : int
        {
            Draft = 0,
            Pending = 1,
            Published = 2,
            Approved = 3,
            Unpublished = 4,
            Rejected = 5,

        }
        public string? Remark { get; set; } // Remark
        public DateTime? PendingDTime { get; set; } // Pending time
        public string? PendingBy { get; set; } // Pending by
        public DateTime? PublishDTime { get; set; } // Publish time
        public string? PublishBy { get; set; } // Publish by
        public DateTime? UnpublishDTime { get; set; } // Unpublish time
        public string? UnpublishBy { get; set; } // Unpublish by
        public DateTime? ApproveDTime { get; set; } // Approve time
        public string? ApproveBy { get; set; } // Approve by
        public DateTime? RejectDTime { get; set; } // Reject time
        public string? RejectBy { get; set; } // Reject by 
        public string ImageUrl { get; set; } = string.Empty; // Link Url Image
        public string SkillJson {get;set;} = string.Empty; // List skill 
        public string Hook {get;set;} = string.Empty; // Hook
        public CourseStatus Status { get; set; } = CourseStatus.Draft; // Course status
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}
