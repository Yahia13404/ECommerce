using E_commerce.Application.Common;
using E_commerce.Application.DTO_S.Orders;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface IOrderServices
    {
        Task<Result<OrderToReturnDto>> CreateOrderAsync (string Email, OrderDto orderDto ,CancellationToken ct =default );
        Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersByEmailAsync(string Email, CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodAsync(CancellationToken ct = default);
        Task<Result<OrderToReturnDto>> GetOrderByIdandEmailAsync(Guid Id, string Email , CancellationToken ct = default);



    }
}
