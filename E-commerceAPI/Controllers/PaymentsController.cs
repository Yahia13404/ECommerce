using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceAPI.Controllers
{

    public class PaymentsController : ApiBaseController
    {
        private readonly IPaymentServices paymentServices;

        public PaymentsController(IPaymentServices paymentServices)
        {
            this.paymentServices = paymentServices;
        }


        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketId, CancellationToken ct = default)
        {
            var result = await paymentServices.CreateOrUpdatePaymentIntentAsync(basketId, ct);
            
            return ToActionResult(result);

        }

    }
}
