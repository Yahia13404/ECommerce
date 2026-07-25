using E_commerce.domain.Contracts;
using E_commerce.Infrastructure.Data;
using E_commerce.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace E_commerceAPI.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrationAndSeedAsync(this WebApplication app ) 
        {
            var Scope = app.Services.CreateScope();
           var seeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            await seeder.SeedAsync() ;



            var IdentitySeeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await IdentitySeeder.SeedAsync();


        }
    }
}
