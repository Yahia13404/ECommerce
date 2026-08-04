using AutoMapper;
using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Orders;
using E_commerce.Application.Specification;
using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Orders;
using E_commerce.domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IBasketRepository basketRepository;

        public OrderServices(IMapper mapper , IUnitOfWork unitOfWork , IBasketRepository basketRepository)
        {
            this.mapper = mapper;
            this.unitOfWork = unitOfWork;
            this.basketRepository = basketRepository;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(string Email, OrderDto orderDto, CancellationToken ct = default)
        {
           var basket = await  basketRepository.GetBasketAsync(orderDto.BasketId , ct );
            if(basket == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound( "Basket.NotFounf", "Basket is not found")) ;
            }
             
            if(basket.Items.Count == 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Validation("Basket.Empty", "Basket is empty"));
            }
            
            var productRepo = unitOfWork.GetRepository<Product , int >();
            var ProductIds = basket.Items.Select(i => i.Id).ToHashSet();
            var Products = await productRepo.GetAllWithSpecificationAsync(new ProductWithIdsSpecifications(ProductIds) , ct);
            
            var OrderItems = new List<OrderItem>(basket.Items.Count);
            foreach ( var item in basket.Items )
            {
                var Product = Products.FirstOrDefault(p => p.Id == item.Id);
                if(Product == null)
                {
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product.NotFound", $"Product with id {item.Id} is not found"));
                }

                OrderItems.Add(new OrderItem
                {
                    Product = new ProductItemOrdered
                    {
                        ProductId = Product.Id,
                        ProductName = Product.Name,
                        PictureUrl = Product.PictureUrl
                    },
                    Price = Product.Price,
                    Quantity = item.Quantity
                }); 
               
            }
            var orderAddress = mapper.Map<OrderAddress>(orderDto.ShippingAddress);

            var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId, ct);
            if (deliveryMethod == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("DeliveryMethod.NotFound", $"Delivery method with id {orderDto.DeliveryMethodId} is not found"));
            }
            var subtotal = OrderItems.Sum(i => i.Price * i.Quantity);

            var order = new Order
            {
                BuyerEmail = Email,
                ShippingAddress = orderAddress,
                DeliveryMethod = deliveryMethod,
                DeliveryMethodId = deliveryMethod.Id,
                Items = OrderItems,
                SubTotal = subtotal,
                PaymentIntentId = basket.PaymentIntentId
            };


            unitOfWork.GetRepository<Order, Guid>().Add(order);
            var result = await unitOfWork.SavaChangesAsync(ct);

            if (result <= 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Failure("Order.CreationFailed", "Failed to create order"));
            }
            await basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);

            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodAsync(CancellationToken ct = default)
        {
            var deliveryMethods = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync(ct);
            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersByEmailAsync(string Email, CancellationToken ct = default)
        {
            var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllWithSpecificationAsync(new OrderSpecification(Email));
            return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));

        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdandEmailAsync(Guid Id, string Email, CancellationToken ct = default)
        {
            var order = await unitOfWork.GetRepository<Order, Guid>().GetByIdWithSpecificationsAsync(new OrderSpecification(Id,Email));
            if(order == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Order.NotFound", $"Order with id {Id} is not found"));
            }
            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
        }
    }
}
