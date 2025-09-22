using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DomainLayer.Models.ProductModule
{
    public class Product:BaseEentity<int>
    {
       
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
       
        public string ImageUrl { get; set; }
        public ProductBrand ProductBrand { get; set; } = default!;
        public int BrandId { get; set; }
        public ProductType ProductType { get; set; } = default!;
        public int TypeId { get; set; }
        public int Stock { get; set; }   // اضيف هنا


    }
}
