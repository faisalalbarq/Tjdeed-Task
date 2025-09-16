

namespace Task_Simple_E_Commerce_API.Services
{
    public interface IPaymentService
    {
        Task<PaymentIntentResponseDto> CreatePaymentIntentAsync(int orderId, string userId);
        Task HandleWebhookAsync(string json, string signatureHeader);
    }
}