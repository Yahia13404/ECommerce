using AutoMapper;
using E_commerce.Application.DTO_S.Baskets;
using E_commerce.domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Profiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();  
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}
