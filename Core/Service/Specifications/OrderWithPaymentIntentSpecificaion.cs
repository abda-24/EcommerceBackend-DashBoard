using DomainLayer.Models.OrderModule;

namespace Services.Specifications
{
    public class OrderWithPaymentIntentSpecificaion:BaseSpecification<Order,Guid>
    {
        public OrderWithPaymentIntentSpecificaion(string paymentIntentId):base(O=>O.PaymentIntentId == paymentIntentId)
        {
            
        }
    }
}
