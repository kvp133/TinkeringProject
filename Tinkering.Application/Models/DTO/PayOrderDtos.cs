using System.ComponentModel.DataAnnotations;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Models.DTO
{
    public class CreatePayOrderRequest
    {
        [Required]
        public long CourseId { get; set; }
    }
    public class PayOrderResponse
    {
        public long OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public long CourseId { get; set; }
        public string CourseSlug { get; set; } = string.Empty;
        public long TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string CheckoutUrl { get; set; } = string.Empty;
        public string QrCodeImage { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string Bin { get; set; } = string.Empty;
        public string CourseTitleSnapshot { get; set; } = string.Empty;
        public DateTime CreateDTimeUTC { get; set; }
    }
    public class UpdatePayOrderRequest
    {
        public string Status { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string CheckoutUrl { get; set; } = string.Empty;
        public string QrCodeImage { get; set; } = string.Empty;
    }
    public class DeletePayOrderRequest
    {
        public long OrderId { get; set; }
    }
    public class GetPayOrderByIdRequest
    {
        public long OrderId { get; set; }
    }
    public class GetPayOrderByOrderCodeRequest
    {
        public string OrderCode { get; set; } = string.Empty;
    }
    public class GetPayOrdersRequest
    {
        public PagedRequest PagedRequest { get; set; } = new PagedRequest();
    }
    public class GetPayOrdersResponse
    {
        public List<PayOrderResponse> PayOrders { get; set; } = new List<PayOrderResponse>();
    }
    public class GetPayOrderByOrderCodeResponse
    {
        public PayOrderResponse PayOrder { get; set; } = new PayOrderResponse();
    }
    public class GetPayOrderByIdResponse
    {
        public PayOrderResponse PayOrder { get; set; } = new PayOrderResponse();
    }
    public class PayOrderRequest : PagedRequest
    {
        public string? Status { get; set; }
        public long? CourseId { get; set; }

    }
}