namespace Tinkering.Application.Interfaces
{
    public interface IPayOrderNotificationService
    {
        Task SendPaymentSuccessNotificationAsync(string userId, long orderId, string orderCode, long courseId, string courseTitle, long amount);
    }
}
