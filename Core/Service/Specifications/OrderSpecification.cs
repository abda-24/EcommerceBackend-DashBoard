using DomainLayer.Models.OrderModule;

namespace Services.Specifications
{
    public class OrderSpecification:BaseSpecification<Order,Guid>
    {
        public OrderSpecification(string Email):base(o=>o.UserEmail==Email)
        {
            AddInclude(O => O.deliveryMethod);
            AddInclude(O=>O.Items);
            AddOrderDescending(O => O.OrderDate);
            
        }
        public OrderSpecification(Guid Id ):base(O=>O.Id ==  Id) 

        {
            AddInclude(O => O.deliveryMethod);
            AddInclude(O=>O.Items);
        }
    }
}
