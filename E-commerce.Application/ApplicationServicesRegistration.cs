using E_commerce.Application.Contracts;
using E_commerce.Application.Profiles;
using E_commerce.Application.Services;
using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => c.AddProfile(new ProductProfile()), typeof(ApplicationServicesRegistration).Assembly) ;
            services.AddScoped<IProductServices, ProductServices>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddSingleton<ICacheServices , CacheServices>();

            services.AddScoped<IIdentityServices, IdentityServices>();
            services.AddScoped<IAuthenticationServices , AuthenticationServices>();
            services.AddScoped<ITokenServices, TokenServices>();
            services.AddScoped<IOrderServices, OrderServices>();
            services.AddScoped<IPaymentServices, PaymentServices>();

            return services;
        }
    }
}
