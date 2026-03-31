using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Services
{
    public interface IPayOrderService
    {
        Task<ApiResponse<PayOrderResponse>> CreatePayOrderAsync(CreatePayOrderRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PayOrderResponse>> GetPayOrderByIdAsync(long orderId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResult<PayOrderResponse>>> GetPayOrdersAsync(PagedRequest request, string? status = null, long? courseId = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<bool>> ProcessWebhookAsync(PayOSWebhookRequest webhookRequest, string signature, CancellationToken cancellationToken = default);
    }
}
    