using DomainLayer.Models.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    class ProductCountSpecification:BaseSpecification<Product,int>
    {
        public ProductCountSpecification(ProductQueryParms productQueryParms) : base(P =>
                (!productQueryParms.BrandId.HasValue || P.BrandId == productQueryParms.BrandId) &&
                (!productQueryParms.TypeId.HasValue || P.TypeId == productQueryParms.TypeId) &&
                (string.IsNullOrWhiteSpace(productQueryParms.SearchValue) ||
                 P.Name.ToLower().Contains(productQueryParms.SearchValue.ToLower())))
        {
            
        }

    }
}
