using AutoMapper;
using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Baskets;
using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdataBasketAsync(BasketDto Basket, CancellationToken ct = default)
        {
            var CustomerBasket = mapper.Map<CustomerBasket>(Basket);
            var Result  = await basketRepository.CreateOrUpdateBasketAsync(CustomerBasket, TimeSpan.FromDays(1)  , ct);
            return Result is not null ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(Result)) : Result<BasketDto>.Fail
                (Error.Failure("CreateOrUpdate Basket.Failure", "Cannot Set this Basket"));  
        }

        public async Task<Result<bool>> DeleteBasketAsync(string Id, CancellationToken ct = default)
        {
           var result = await basketRepository.DeleteBasketAsync(Id, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("DeleteBasket.Failure" , "Cannot Delete this Basket")) ; 
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string Id, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(Id, ct);
            if (basket is null)
            {
                return Result<BasketDto>.Fail(Error.NotFound("GetBasket.NotFound", "Cannot Find this Basket"));
            }
            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));

        }

      
    }
}
