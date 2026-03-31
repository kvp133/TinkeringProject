using Microsoft.AspNetCore.SignalR;
using Tinkering.WEBAPI.Hubs;

namespace Tinkering.WEBAPI.Services
{
    public class PayOrderNotificationService : Tinkering.Application.Interfaces.IPayOrderNotificationService
    {
        private readonly IHubContext<PayOrderHub> _hubContext;

        public PayOrderNotificationService(IHubContext<PayOrderHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendPaymentSuccessNotificationAsync(string userId, long orderId, string orderCode, long courseId, string courseTitle, long amount)
        {
            await _hubContext.Clients.User(userId).SendAsync("PaymentSuccess", new
            {
                OrderId = orderId,
                OrderCode = orderCode,
                CourseId = courseId,
                CourseTitle = courseTitle,
                Amount = amount,
                Message = "Thanh toán thành công! Bạn đã được ghi danh vào khóa học."
            });
        }
    }
}
