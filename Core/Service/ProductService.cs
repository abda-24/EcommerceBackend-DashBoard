using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.ProductModule;
using ServiceAbstraction;
using Services.Specifications;
using Shared;
using Shared.DataTransferObjects;

namespace Service
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandAsync()
        {
            var Repo = _unitOfWork.GetRepository<ProductBrand, int>();
            var Brands = await Repo.GetAllAsync();
          var BrandDto=   _mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(Brands);
            return BrandDto;
        }

        public async Task<PagePaginateResult<ProductDto>> GetAllProductsAsync(ProductQueryParms productQueryParms)
        {
            var Repo = _unitOfWork.GetRepository<Product, int>();
            var specification = new ProductWithBrandSpecification(productQueryParms);
            var products = await Repo.GetAllAsync(specification);
            var Data = _mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>>(products);
            var ProductCount = products.Count();
            var countspec = new ProductCountSpecification(productQueryParms);
            var TotalCount = await Repo.CountAsync(countspec);
            return new PagePaginateResult<ProductDto> (productQueryParms.PageIndex,ProductCount, TotalCount,Data);
            
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {

            var type = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductType>,IEnumerable<TypeDto>>(type);

        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var Specification = new ProductWithBrandSpecification(id);
           var prodct = await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(Specification);
            if(prodct is null)
            {
                throw new ProductNotFoundException(id);
            }
            return _mapper.Map<Product, ProductDto>(prodct);
        }
    }
}
