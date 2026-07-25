using E_commerce.Application.Contracts;
using E_commerce.domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class CacheServices : ICacheServices
    {
        private readonly ICacheRepository cacheRepository;

        public CacheServices(ICacheRepository cacheRepository) 
        {
            this.cacheRepository = cacheRepository;
        }

        public Task<string?> GetAsync(string cacheKey, CancellationToken ct = default)
        {
            return cacheRepository.GetAsync(cacheKey, ct);
        }

        public Task SetAsync(string cacheKey, object cacheValue, TimeSpan timeToLive, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
            return cacheRepository.SetAsync(cacheKey, json, timeToLive, ct);
        }
    }
}
