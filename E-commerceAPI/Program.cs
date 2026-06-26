
using E_commerce.Application;
using E_commerce.Infrastructure;
using E_commerce.Infrastructure.Data;
using E_commerceAPI.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_commerceAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           
            builder.Services.AddControllers();
            builder.Services.AddInfraStructureServices(builder.Configuration);
            builder.Services.AddApplicationServices(); 

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();
            await app.MigrationAndSeedAsync(); 
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
