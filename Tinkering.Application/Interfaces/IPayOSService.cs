using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Net.payOS.Types;

namespace Tinkering.Application.Interfaces
{
    public interface IPayOSService
    {
        Task<ApiResponse<PayOSPaymentResponse>> CreatePaymentAsync(PayOSPaymentRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PayOSPaymentStatus>> GetPaymentStatusAsync(string orderCode, CancellationToken cancellationToken = default);
        Task<ApiResponse<bool>> VerifyPaymentAsync(string paymentId, CancellationToken cancellationToken = default);
        Task<ApiResponse<bool>> ConfirmWebhookAsync(string webhookUrl, CancellationToken cancellationToken = default);
        Task<ApiResponse<bool>> VerifyWebhookSignature(string signature, PayOSWebhookRequest webhookData, CancellationToken cancellationToken = default);
        string BuildSignatureDataString(PayOSWebhookRequest webhookData);
        ApiResponse<bool> VerifyPaymentWebhook(WebhookType webhookBody);
        WebhookType ConvertToWebhookType(PayOSWebhookRequest webhookRequest);
    }
}
