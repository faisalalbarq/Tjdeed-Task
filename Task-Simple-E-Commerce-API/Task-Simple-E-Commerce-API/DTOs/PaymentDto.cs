namespace Task_Simple_E_Commerce_API.DTOs
{
    public class CreatePaymentIntentDto
    {
        public int OrderId { get; set; }
    }

    public class PaymentIntentResponseDto
    {
        public string ClientSecret { get; set; }
        public string PublishableKey { get; set; }
    }
}