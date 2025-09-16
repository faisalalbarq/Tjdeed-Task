

namespace Task_Simple_E_Commerce_API.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly StripeConfig _stripeConfig;

        public PaymentService(ApplicationDbContext context, StripeConfig stripeConfig)
        {
            _context = context;
            _stripeConfig = stripeConfig;
            StripeConfiguration.ApiKey = _stripeConfig.SecretKey;
        }

        public async Task<PaymentIntentResponseDto> CreatePaymentIntentAsync(int orderId, string userId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId)
                ?? throw new Exception("Order not found");

            if (order.Status != "Pending")
                throw new Exception("Order is not in pending status");

            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(order.TotalAmount * 100), // Convert to cents
                Currency = "usd",
                Metadata = new Dictionary<string, string>
                {
                    { "orderId", order.Id.ToString() },
                    { "userId", userId.ToString() }
                }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            return new PaymentIntentResponseDto
            {
                ClientSecret = intent.ClientSecret,
                PublishableKey = _stripeConfig.PublishableKey
            };
        }

        public async Task HandleWebhookAsync(string json, string signatureHeader)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signatureHeader,
                    _stripeConfig.WebhookSecret
                );

                if (stripeEvent.Type == "payment_intent.succeeded" /*Events.PaymentIntentSucceeded*/)

                {
                    var paymentIntent = (PaymentIntent)stripeEvent.Data.Object;
                    var orderId = int.Parse(paymentIntent.Metadata["orderId"]);

                    var order = await _context.Orders.FindAsync(orderId)
                        ?? throw new Exception("Order not found");

                    order.Status = "Paid";
                    order.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                }
            }
            catch (StripeException e)
            {
                throw new Exception($"Stripe webhook error: {e.Message}");
            }
        }
    }
}