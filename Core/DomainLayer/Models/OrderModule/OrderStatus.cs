using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
    public enum OrderStatus
    {
        Pending =0,
        PaymentRecevied =1,
        Failed =2
    }
}
