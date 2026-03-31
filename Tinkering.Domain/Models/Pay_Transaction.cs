using System;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Domain.Models
{
    /// <summary>
    /// Payment provider transaction record (from PayOS callbacks/polling).
    /// </summary>
    public class Pay_Transaction : IBaseModel
    {
        [Key]
        public long TransactionId { get; set; }

        public long OrderId { get; set; }

        [StringLength(100)]
        public string Provider { get; set; } = "PayOS";

        [StringLength(100)]
        public string ProviderTransactionCode { get; set; } = string.Empty;

        public long Amount { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Pending"; // Pending, Succeeded, Failed, Refunded

        [StringLength(255)]
        public string? Method { get; set; } // e.g., QR, Card

        [StringLength(1000)]
        public string? RawPayloadJson { get; set; }

        // Navigation
        public virtual Pay_Order? Order { get; set; }

        // Audit
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


