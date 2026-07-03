using AutoMapper;
using E_commerce.Application.Common;
using E_commerce.Application.Contracts;
using E_commerce.Application.DTO_S.Products;
using E_commerce.Application.Params;
using E_commerce.Application.Specification;
using E_commerce.domain.Contracts;
using E_commerce.domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        { 
            var spec = new ProductSpecification(queryParams);
            var Products = await unitOfWork.GetRepository<Product, int>().GetAllWithSpecificationAsync(spec, ct);
            var MappedProducts = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductDto>>(Products);
            var CountSpec = new ProductCountSpecification(queryParams);
            var TotalCount = await unitOfWork.GetRepository<Product, int>().GetProductCountWithSpecificationAsync(CountSpec, ct);
            return Result<PaginatedResult<ProductDto>>.Ok(new PaginatedResult<ProductDto>(MappedProducts , queryParams.PageIndex ,
                Products.Count  , TotalCount));
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var Brands = await unitOfWork.GetRepository<ProductsBrand , int >().GetAllAsync(ct);
            var MappedBrands = mapper.Map<IReadOnlyList<ProductsBrand> , IReadOnlyList<BrandDto>>(Brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(MappedBrands); 
        }
        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var Types = await unitOfWork.GetRepository<ProductsType, int>().GetAllAsync(ct);
            var MappedTypes = mapper.Map<IReadOnlyList<ProductsType>, IReadOnlyList<TypeDto>>(Types);
            return Result<IReadOnlyList<TypeDto>>.Ok(MappedTypes);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductSpecification(id);

            var Product = await unitOfWork.GetRepository<Product , int>().GetByIdWithSpecificationsAsync(spec, ct); 
            if(Product == null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound ", $"Product with Id {id} is Not Found")); 

            }
            var MappedProduct = mapper.Map<Product ,  ProductDto>(Product);
            return MappedProduct;
        }
    }
}
