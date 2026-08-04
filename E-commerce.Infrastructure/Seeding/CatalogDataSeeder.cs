using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Orders;
using E_commerce.domain.Entities.Products;
using E_commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Seeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pending = await dbContext.Database.GetPendingMigrationsAsync();
                if (pending.Count() > 0)
                {
                    await dbContext.Database.MigrateAsync();
                }
                var SeedPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmptyAsync<ProductsBrand>(SeedPath, "brands.json", ct);
                await SeedIfEmptyAsync<ProductsType>(SeedPath, "types.json", ct);
                await SeedIfEmptyAsync<Product>(SeedPath, "products.json", ct);
                await SeedIfEmptyAsync<DeliveryMethod>(SeedPath, "delivery.json", ct);

            }
            catch (Exception ex) 
            {
                logger.LogError(ex, "Failed To Seed Data");
                throw;
            }
            
        }

        private async Task SeedIfEmptyAsync<T>(string root, string FileName, CancellationToken ct) where T : class 
        {
            if(await dbContext.Set<T>().AnyAsync(ct))  return ;
            var FilePath = Path.Combine(root, FileName);
            if (!File.Exists(FilePath))
            {
                logger.LogWarning($"Seed File Not Found {FilePath}");
                return ;
            }
            await using var stream = File.OpenRead(FilePath);
            var Items = await JsonSerializer.DeserializeAsync<List<T>>(stream , new JsonSerializerOptions { PropertyNameCaseInsensitive = true } , ct);
            if(Items?.Count  > 0)
                await dbContext.Set<T>().AddRangeAsync(Items,ct);
            await dbContext.SaveChangesAsync(ct);

        }
    }
}
