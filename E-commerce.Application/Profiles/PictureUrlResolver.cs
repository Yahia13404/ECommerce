using AutoMapper;
using E_commerce.Application.DTO_S.Products;
using E_commerce.domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Profiles
{
    public class PictureUrlResolver(IOptions<UrlSettings> options) : IValueResolver<Product, ProductDto, string?>
    {
        private readonly UrlSettings _urlsettings = options.Value;
        public string? Resolve(Product source, ProductDto destination, string? destMember, ResolutionContext context)
        {
            if(string.IsNullOrEmpty(source.PictureUrl))
                return null;
            var BaseUrl= _urlsettings.BaseUrl.TrimEnd('/');
            var Path = source.PictureUrl.TrimStart('/');
            return $"{BaseUrl}/Files/{Path}"; 

            
        }

        
    }
    public class UrlSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
    }
}   
    
