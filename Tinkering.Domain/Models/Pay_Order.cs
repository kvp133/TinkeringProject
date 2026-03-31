using System;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Represents a PayOS order created for checkout.
    /// </summary>
    public class Pay_Order : IBaseModel
    {
        [Key]
        public long OrderId { get; set; }

        /// <summary>
        /// Merchant-defined unique code used with PayOS (idempotency key in provider).
        /// </summary>
        [Required]
        [StringLength(100)]
        public string OrderCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Total amount in smallest currency unit (e.g., VND).
        /// </summary>
        public long TotalAmount { get; set; }

        [StringLength(10)]
        public string Currency { get; set; } = "VND";

        /// <summary>
        /// High-level order status: Pending, Paid, Failed, Canceled, Refunded.
        /// </summary>
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime? ExpiresAt { get; set; }

        [StringLength(1000)]
        public string? CheckoutUrl { get; set; }

        [StringLength(1000)]
        public string? QrCodeUrl { get; set; }
        [StringLength(1000)]
        public string? QrCodeImage { get; set; }

        // Single-course purchase details (replacing Pay_OrderItem)
        /// <summary>
        /// FK to Mst_Course.
        /// </summary>
        public long CourseID { get; set; }

        [StringLength(255)]
        public string CourseTitleSnapshot { get; set; } = string.Empty;

        public long UnitPrice { get; set; }

        public int Quantity { get; set; } = 1;

        public long LineTotal { get; set; }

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


