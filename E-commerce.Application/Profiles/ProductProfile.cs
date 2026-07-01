using AutoMapper;
using E_commerce.Application.DTO_S.Products;
using E_commerce.domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Profiles
{
    public class ProductProfile : Profile
     {
        public ProductProfile()
        {
            CreateMap<ProductsBrand,BrandDto>();
            CreateMap<ProductsType ,  TypeDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(dist => dist.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
                .ForMember(dist => dist.TypeName, opt => opt.MapFrom(src => src.Type.Name))
                .ForMember(dist => dist.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>()) ;
            

        }
    }
}
