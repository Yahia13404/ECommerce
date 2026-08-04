using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ApiBaseController

    {
        private readonly IOrderServices orderServices;

        public OrderController(IOrderServices orderServices)
        {
            this.orderServices = orderServices;
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder([FromBody ] OrderDto orderDto, [FromQuery] string email ,CancellationToken ct = default)
        {
           return ToActionResult(await orderServices.CreateOrderAsync(email, orderDto, ct));
        }



        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethod(CancellationToken ct )
        {
            return ToActionResult(await orderServices.GetAllDeliveryMethodAsync( ct));
        }


        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersByEmail([FromQuery] string email,CancellationToken ct)
        {
            return ToActionResult(await orderServices.GetAllOrdersByEmailAsync( email ,ct));
        }


        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdAndEmail(Guid Id,[FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await orderServices.GetOrderByIdandEmailAsync(Id,email, ct));
        }


    }
}

