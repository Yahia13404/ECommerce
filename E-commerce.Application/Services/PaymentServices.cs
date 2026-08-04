using AutoMapper;
using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Baskets;
using E_commerce.Application.Specification;
using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Orders;
using E_commerce.domain.Entities.Products;      
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class PaymentServices : IPaymentServices
    {
        private readonly IBasketRepository basketRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IPaymentGateway paymentGateway;
        private readonly PaymentGatewaySettings _stripe;
        private readonly IMapper mapper;

        public PaymentServices(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IPaymentGateway paymentGateway ,
            IOptions<PaymentGatewaySettings> stripeSettings  , IMapper mapper )
        {
            this.basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.paymentGateway = paymentGateway;
            this._stripe = stripeSettings.Value;
            this.mapper = mapper;
            
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
           var basket = await  basketRepository.GetBasketAsync(basketId , ct);
            if (basket is null)
            {
                return Result<BasketDto>.Fail(Error.NotFound("Basket not found" , $"Basket with {basketId} not found "));
            }

            if (basket.Items.Count == 0)
            {
                return Result<BasketDto>.Fail(Error.Validation("Basket is empty", $"Basket with {basketId} is empty "));
            }

            var productRepo = unitOfWork.GetRepository<Product , int>();
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = await productRepo.GetAllWithSpecificationAsync(new ProductWithIdsSpecifications(productIds));

            foreach (var item in basket.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.Id);
                if (product is null)
                {
                    return Result<BasketDto>.Fail(Error.NotFound("Product not found", $"Product with {item.Id} not found "));
                }
                
                    item.Price = product.Price;
                
            }

            var deliveryRepo = unitOfWork.GetRepository<DeliveryMethod, int>(); 
            var deliveryMethod = await deliveryRepo.GetByIdAsync(basket.DeliveryMethodId.Value , ct);  
            if (deliveryMethod is null)
            {
                return Result<BasketDto>.Fail(Error.NotFound("Delivery method not found", $"Delivery method with {basket.DeliveryMethodId} not found "));
            }

            basket.ShippingPrice = deliveryMethod.Cost;
            
            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var amount = (long) Math.Round(subTotal + deliveryMethod.Cost * 100m);
            if(!string.IsNullOrEmpty(basket.PaymentIntentId))
            {   
                 var result =  await paymentGateway.UpdatePaymentIntentAsync(basket.PaymentIntentId , amount , ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;  
            }
            else
            {
                var result = await paymentGateway.CreatePaymentIntentAsync(amount , _stripe.DefaultCurrency , ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }

            await basketRepository.CreateOrUpdateBasketAsync(basket , ct:ct);
            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));


        }
    }

    public class PaymentGatewaySettings
    {
        public string SecretKey { get; set; } = default!;
        public string DefaultCurrency { get; set; } = "USD";
    }
}
