using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface ICacheServices
    {
        Task<string?> GetAsync(string cacheKey, CancellationToken ct = default); 
        Task SetAsync(string cacheKey, object cacheValue , TimeSpan timeToLive  ,CancellationToken ct = default);

    }
}
