using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.ProductModule
{
    public class ProductType:BaseEentity<int>
    {
        public string Name { get; set; } = default!;
    }
}
