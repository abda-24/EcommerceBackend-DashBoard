using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Service;
using ServiceAbstraction;
using ServicesAbstraction;

namespace Services
{
    public class ServiceManger(IUnitOfWork _unitOfWork,IMapper _mapper,IBusketRepository _busketRepository,IConfiguration _configuration,UserManager<ApplicationUser> _userManager) : IServiceManger
    {
        private readonly Lazy<IProductService> _LazyproductService = new Lazy<IProductService>(()=> new ProductService(_unitOfWork,_mapper));
        public IProductService ProductService => _LazyproductService.Value;

        private readonly Lazy<IBusketService> _LazybusketService = new Lazy<IBusketService>(() => new BusketService(_busketRepository, _mapper));
        public IBusketService BusketService => _LazybusketService.Value;

        private readonly Lazy<IAuthenticationServices> _LazyauthenticationServices = new Lazy<IAuthenticationServices>(() => new AuthenticationServices(_userManager,_mapper,_configuration));
        public IAuthenticationServices AuthenticationServices =>  _LazyauthenticationServices.Value;

        private readonly Lazy<IOrderService> _LazyorderService = new Lazy<IOrderService>(()=> new OrderService(_mapper,_busketRepository,_unitOfWork));
        public IOrderService OrderService => _LazyorderService.Value;

        private readonly Lazy<IPaymentService> _LazypaymentService = new Lazy<IPaymentService>(()=> new PaymentService(_configuration,_unitOfWork,_busketRepository,_mapper));
        public IPaymentService paymentService => _LazypaymentService.Value;
    }
}
