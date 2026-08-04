using AutoMapper;
using E_commerce.Application.DTO_S.Orders;
using E_commerce.domain.Entities.Orders;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Profiles
{
    public class OrderItemPictureUrlResolver(IOptions<UrlSettings>  options) : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly UrlSettings _urlSettings = options.Value;
  
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.Product.PictureUrl))
            {
                return $"{_urlSettings.BaseUrl}/Files/{source.Product.PictureUrl}";
            }
            return string.Empty;
        }
    }
    
}
