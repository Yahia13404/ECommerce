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
            var DbContext = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var CatalogLogger = Scope.ServiceProvider.GetRequiredService<ILogger<CatalogDataSeeder>>();
            var pending = await DbContext.Database.GetPendingMigrationsAsync();
            if (pending.Count() > 0) 
            {
                await DbContext.Database.MigrateAsync(); 
            }
            CatalogDataSeeder catalogDataSeeder = new CatalogDataSeeder(DbContext,CatalogLogger);
            await catalogDataSeeder.SeedAsync();


        }
    }
}
