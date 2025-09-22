using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IServiceManger
    {
        public IProductService ProductService { get; }
        public IBusketService BusketService { get; }
        public IAuthenticationServices AuthenticationServices { get; }
        public IOrderService OrderService { get; }
        public IPaymentService paymentService { get; }
    }
}
