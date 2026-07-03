using E_commerce.Application.Common;
using E_commerce.Application.DTO_S.Products;
using E_commerce.Application.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Contracts
{
    public interface IProductServices
    {
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams , CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);

        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);


        Task<Result<ProductDto>> GetProductByIdAsync(int id,CancellationToken ct = default);
    }
}
