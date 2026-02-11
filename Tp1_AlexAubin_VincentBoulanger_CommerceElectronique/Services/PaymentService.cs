using Stripe;
using System.Collections.Generic;

namespace Tp1_AlexAubin_VincentBoulanger_CommerceElectronique.Services
{
    public class PaymentService
    {
        public string CreatePaymentIntent(decimal amount)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = "eur",
                PaymentMethodTypes = new List<string> { "card" },
            };
            var service = new PaymentIntentService();
            var paymentIntent = service.Create(options);
            return paymentIntent.ClientSecret;
        }
    }
}
