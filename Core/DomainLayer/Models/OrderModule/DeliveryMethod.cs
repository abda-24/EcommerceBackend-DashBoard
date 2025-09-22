using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
    public class DeliveryMethod:BaseEentity<int>
    {
        public string ShortName { get; set; } = default!;
        public string Description { get; set; } = default!;      
         public decimal Price { get; set; }          
         public string DeliveryTime { get; set; } = default!;
    }
}
