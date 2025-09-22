using DomainLayer.Models.ProductModule;
using Shared;

namespace Services.Specifications
{
    public class ProductWithBrandSpecification : BaseSpecification<Product, int>
    {
        public ProductWithBrandSpecification(ProductQueryParms productQueryParms)
            : base(P =>
                (!productQueryParms.BrandId.HasValue || P.BrandId == productQueryParms.BrandId) &&
                (!productQueryParms.TypeId.HasValue || P.TypeId == productQueryParms.TypeId) &&
                (string.IsNullOrWhiteSpace(productQueryParms.SearchValue) ||
                 P.Name.ToLower().Contains(productQueryParms.SearchValue.ToLower())))
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);

            switch (productQueryParms.ProductSortingOptions)
            {
                case ProductSorting.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSorting.NameDesc:
                    AddOrderDescending(P => P.Name);
                    break;
                case ProductSorting.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
                case ProductSorting.PriceDesc:
                    AddOrderDescending(P => P.Price);
                    break;
                default:
                    break;
            }
            ApplyPagination(productQueryParms.PageSize, productQueryParms.PageIndex);
        }

        // Get Product By Id
        public ProductWithBrandSpecification(int id)
            : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);
        }
    }
}
