using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Products;
using E_commerce.Application.Params;
using E_commerce.Application.Services;
using E_commerceAPI.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductServices productServices) : ApiBaseController
    {    
        [HttpGet]
        [Authorize]
        [RedisCache(5000000)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams, CancellationToken ct)
        {   
            var Products = await productServices.GetAllProductAsync(queryParams  ,  ct); 
           var Result = ToActionResult<PaginatedResult<ProductDto>> (Products);
            return Result;

        }

        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var Brands = await productServices.GetAllBrandsAsync();
            var Result = ToActionResult(Brands);
            return Result;

        }
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var Types = await productServices.GetAllTypesAsync();
            var Result = ToActionResult(Types);
            return Result;

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id , CancellationToken ct)
        {
            var Product = await productServices.GetProductByIdAsync(id);
            var Result = ToActionResult(Product);
            return Result;

        }

    }
}
