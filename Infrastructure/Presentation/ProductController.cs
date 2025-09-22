using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServicesAbstraction;
using Shared;
using Shared.DataTransferObjects;
using System.Threading.Tasks;

namespace Presentation
{
    public class ProductController(IServiceManger _serviceManger) : BaseController
    {
        [HttpGet]
        [Authorize]
        [Cach]
        public async Task<ActionResult<PagePaginateResult<IEnumerable<ProductDto>>>> GetAllProducts([FromQuery]ProductQueryParms productQueryParms)
        {
            var products = await _serviceManger.ProductService.GetAllProductsAsync(productQueryParms);
            return Ok(products);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _serviceManger.ProductService.GetProductByIdAsync(id);
            return Ok(product);
        }


        [HttpGet("Types")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var types = await _serviceManger.ProductService.GetAllTypesAsync();
            return Ok(types);
        }

        [HttpGet("Brands")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        {
            var brands = await _serviceManger.ProductService.GetAllBrandAsync();
            return Ok(brands);
        }
    }
}
