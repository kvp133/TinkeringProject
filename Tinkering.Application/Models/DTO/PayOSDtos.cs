using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    // Request model for creating payment
    public class PayOSPaymentRequest
    {
        public int OrderId { get; set; }
        [Required]
        [Range(1000, long.MaxValue, ErrorMessage = "Amount must be at least 1000 VND")]
        public long Amount { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Url]
        public string ReturnUrl { get; set; } = string.Empty;

        [Required]
        [Url]
        public string CancelUrl { get; set; } = string.Empty;

        public long ExpiredAt { get; set; } = DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds();
    }

    // Response model for payment creation
    public class PayOSPaymentResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public PayOSPaymentData? Data { get; set; }
    }

    public class PayOSPaymentData
    {
        public string PaymentId { get; set; } = string.Empty;
        public string CheckoutUrl { get; set; } = string.Empty;
        public string? QrCode { get; set; }
        public string? Status { get; set; }
        public string? AccountNumber { get; set; }
        public string? Bin { get; set; }
        public string? Currency { get; set; }
    }

    // Response model for payment status
    public class PayOSPaymentStatus
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public PayOSPaymentStatusData? Data { get; set; }
    }

    public class PayOSPaymentStatusData
    {
        public string PaymentId { get; set; } = string.Empty;
        public string OrderCode { get; set; } = string.Empty;
        public int Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }

    // Webhook request model
    public class PayOSWebhookRequest
    {
        public string code { get; set; } = string.Empty;
        public string desc { get; set; } = string.Empty;
        public bool success { get; set; }
        public PayOSWebhookData? data { get; set; }
        public string signature { get; set; } = string.Empty;
    }

    public class PayOSWebhookData
    {
        public int orderCode { get; set; }
        public int amount { get; set; }
        public string description { get; set; } = string.Empty;
        public string accountNumber { get; set; } = string.Empty;
        public string accountName { get; set; } = string.Empty;
        public string reference { get; set; } = string.Empty;
        public string transactionDateTime { get; set; } = string.Empty;
        public string currency { get; set; } = string.Empty;
        public string paymentLinkId { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
        public string desc { get; set; } = string.Empty;
        public string? counterAccountBankId { get; set; }
        public string? counterAccountBankName { get; set; }
        public string? counterAccountName { get; set; }
        public string? counterAccountNumber { get; set; }
        public string? virtualAccountName { get; set; }
        public string? virtualAccountNumber { get; set; }
    }

    // Legacy models for backward compatibility
    public class CreatePaymentRequest
    {
        [Required]
        public long OrderCode { get; set; }

        [Required]
        [Range(1000, int.MaxValue, ErrorMessage = "Amount must be at least 1000 VND")]
        public int Amount { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Url]
        public string ReturnUrl { get; set; } = string.Empty;

        [Required]
        [Url]
        public string CancelUrl { get; set; } = string.Empty;

        public List<PaymentItem>? Items { get; set; }
    }

    public class PaymentItem
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(1000, int.MaxValue)]
        public int Price { get; set; }
    }

    // Legacy response model
    public class PayOSPaymentResponseLegacy
    {
        public int Code { get; set; }
        public string? Desc { get; set; }
        public PaymentDataResponse? Data { get; set; }
    }

    public class PaymentDataResponse
    {
        public int Bin { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountName { get; set; }
        public long Amount { get; set; }
        public string? Description { get; set; }
        public long OrderCode { get; set; }
        public string? Currency { get; set; }
        public string? PaymentLinkId { get; set; }
        public string? Status { get; set; }
        public string? CheckoutUrl { get; set; }
        public string? QrCode { get; set; }
    }
}


