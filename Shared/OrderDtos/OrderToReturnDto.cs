using Shared.IdentityDtos;

namespace Shared.OrderDtos
{
    public class OrderToReturnDto
    {
        public Guid id { get; set; }
        public string userEmail { get; set; } = default!;
        public DateTimeOffset orderDate { get; set; } 
        public AddressDto address { get; set; } = default!;
        public string  deliveryMethod  { get; set; } = default!;
        public string orderStatus { get; set; } = default!;
        public ICollection<OrderItemDto> items { get; set; } = [];
        public decimal subTotal { get; set; }
        public decimal total { get; set; }

    }
}
