using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceAPI.Controllers
{
    
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService basketService;

        public BasketController(IBasketService basketService)
        {
            this.basketService = basketService;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string id, CancellationToken ct)
        {
            
           var basket = await basketService.GetBasketAsync(id, ct);
            
            return ToActionResult (basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdate(BasketDto basket, CancellationToken ct)
        {

            var ResultBasket = await basketService.CreateOrUpdataBasketAsync(basket, ct);

            return ToActionResult(ResultBasket);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id, CancellationToken ct)
        {

            var Result = await basketService.DeleteBasketAsync(id, ct);

            return ToActionResult(Result);
        }

    }
}
