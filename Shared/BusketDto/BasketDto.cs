using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BusketDto
{
    public class BasketDto
    {
        public string Id { get; set; } = default!;
        public string? clientSecret { get; set; }
        public string? paymentIntentId { get; set; }
        public string? deliveryMethodId { get; set; }
        public string? shippingPrice { get; set; } 

        public ICollection<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
    }
}
