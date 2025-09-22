namespace DomainLayer.Models.BusketModule
{
    public class CustomerBasket
    {
        public string Id { get; set; }
        public string? clientSecret { get; set; }
        public string? paymentIntentId { get; set; }
        public string? deliveryMethodId { get; set; }
        public string? shippingPrice { get; set; }
        public ICollection<BusketItem> Items { get; set; } = [];
    }
}
