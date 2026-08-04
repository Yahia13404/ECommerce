using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.Services;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Payment
{
    public class StripePaymentGateway : IPaymentGateway
    {
        private readonly PaymentIntentService paymentIntentServices = new ();

        public StripePaymentGateway(IOptions<PaymentGatewaySettings> options)
        {
            StripeConfiguration.ApiKey = options.Value.SecretKey;
            
        }
        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        {
           var IntentOptions = new PaymentIntentCreateOptions
            {
                Amount = (long)amount, // Convert to cents
                Currency = currency.ToLower(),
                PaymentMethodTypes = ["card"],
            };
            var Intent = await paymentIntentServices.CreateAsync(IntentOptions ,cancellationToken: ct);
           
            return new PaymentIntentResult(Intent.Id , Intent.ClientSecret); 
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(string paymentIntentId, decimal amount, CancellationToken ct = default)
        {
            var IntentOptions = new PaymentIntentUpdateOptions
            {
                Amount = (long)amount, // Convert to cents
                
            };

            var Intent = await paymentIntentServices.UpdateAsync(paymentIntentId, IntentOptions, cancellationToken: ct);

            return new PaymentIntentResult(Intent.Id, Intent.ClientSecret);


        }
    }

   
}
