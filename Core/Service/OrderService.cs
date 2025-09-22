using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Services.Specifications;
using ServicesAbstraction;
using Shared.IdentityDtos;
using Shared.OrderDtos;
using System.Diagnostics;

namespace Services
{
    public class OrderService(IMapper _mapper, IBusketRepository _busketRepository, IUnitOfWork _unitOfWork) : IOrderService
    {
        public async Task<OrderToReturnDto> CreateOrderAsync(OrderDto orderDto, string email)

        {
            var orderAddress = _mapper.Map<AddressDto, OrderAddress>(orderDto.Address);

            var basket = await _busketRepository.GetBasketAsync(orderDto.BasketId)
                ?? throw new BasketNotFoundException(orderDto.BasketId);

            ArgumentException.ThrowIfNullOrEmpty(basket.paymentIntentId);
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();
            var spe = new OrderWithPaymentIntentSpecificaion(basket.paymentIntentId);
            var ExistingOrder = await orderRepo.GetByIdAsync(spe);
            if (ExistingOrder is not null) orderRepo.Remove(ExistingOrder);

            List<OrderItem> orderItems = new();
            var productRepo = _unitOfWork.GetRepository<Product, int>();

            foreach (var item in basket.Items)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);

                orderItems.Add(CreateOrderItem(item));
            }

            var deliveryMethod = await _unitOfWork
                .GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(orderDto.DeliveryMethodeId)
                ?? throw new DeliveryMethodNotFoundException(orderDto.DeliveryMethodeId);

            var subTotal = orderItems.Sum(i => i.Quantity * i.Price);

            var order = new Order(email, deliveryMethod, orderAddress, orderItems, subTotal,basket.paymentIntentId);

            try
            {
                await _unitOfWork.GetRepository<Order, Guid>().AddAsync(order);
                await _unitOfWork.SaveChangeAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[OrderService Error] {ex.InnerException?.Message}");
                throw new Exception($"Failed to save order. InnerException: {ex.InnerException?.Message}", ex);
            }

            return _mapper.Map<Order, OrderToReturnDto>(order);
        }

        private static OrderItem CreateOrderItem(DomainLayer.Models.BusketModule.BusketItem item)
        {
            return new OrderItem
            {
                Product = new ProductOrderItem
                {
                    ProductId = item.Id,
                    PictureUrl = item.PictureUrl,
                    ProductName = item.ProductName,
                },
                Price = item.Price,
                Quantity = item.Quantity,
            };
        }



        public async Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodDto>>(deliveryMethods);
        }

        public async Task<IEnumerable<OrderToReturnDto>> GetAllOrdersAsync(string Email)
        {
            var spe = new OrderSpecification(Email);
            var orders = await _unitOfWork.GetRepository<Order,Guid>().GetAllAsync(spe);
            return _mapper.Map<IEnumerable<Order>,IEnumerable<OrderToReturnDto>>(orders); 
        }

        public async Task<OrderToReturnDto> GetOrderByIdAsync(Guid Id)
        {
            var spe = new OrderSpecification(Id);
            var order = await _unitOfWork.GetRepository<Order,Guid>().GetByIdAsync(spe);
            return _mapper.Map< OrderToReturnDto>(order);
        }
    }
}
