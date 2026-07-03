using E_commerce.domain.Contracts;
using E_commerce.Infrastructure.Data;
using E_commerce.Infrastructure.Repository;
using E_commerce.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure
{
    public static class InfraStructureServicesRegisteration
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection services , IConfiguration configuration) 
        {
          services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("StoreDbConnections"));
            });
            services.AddKeyedScoped<IDataSeeder , CatalogDataSeeder> ("Catalog");

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IConnectionMultiplexer>(opt =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection"));
            }); 
            services .AddScoped<IBasketRepository, BasketRepository>();
            return services;
        }
    }
}
