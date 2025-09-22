using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
    public class Order:BaseEentity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string userEmail, DeliveryMethod deliveryMethod,  OrderAddress orderAddress, ICollection<OrderItem> items, decimal subTotal, string paymentIntentId)
        {
            UserEmail = userEmail;
            this.deliveryMethod = deliveryMethod;
            this.orderAddress = orderAddress;
            Items = items;
            SubTotal = subTotal;
            PaymentIntentId = paymentIntentId;
        }

      

        public string UserEmail { get; set; } = default!;
        public DeliveryMethod deliveryMethod { get; set; } = default!;
        public OrderAddress orderAddress { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; }

        public DateTime CreatedAt { get; set; }  // اضيف هنا

        public int DeliveryMethodId { get; set; } 
        public OrderStatus OrderStatus { get; set; }
        public decimal GetTotal()=> SubTotal+ deliveryMethod.Price;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public string PaymentIntentId { get; set; }




    }
}
