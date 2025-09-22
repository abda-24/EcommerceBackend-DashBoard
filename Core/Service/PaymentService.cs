using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using ServicesAbstraction;
using Shared.BusketDto;
using Stripe;
using Product = DomainLayer.Models.ProductModule.Product;

namespace Services
{
    public class PaymentService(IConfiguration configuration, IUnitOfWork _unitOfWork, IBusketRepository _busketRepository, IMapper _mapper) : IPaymentService
    {
        public async Task<BasketDto> CreateOrUpdatePaymentIntenAsync(string basketId)
        {
            StripeConfiguration.ApiKey = configuration["StripeSettings:SecretKey"];

            var basket = await _busketRepository.GetBasketAsync(basketId)
                         ?? throw new BasketNotFoundException(basketId);

            var productRepo = _unitOfWork.GetRepository<Product, int>();

            foreach (var item in basket.Items)
            {
                var product = await productRepo.GetByIdAsync(item.Id)
                              ?? throw new ProductNotFoundException(item.Id);
                item.Price = product.Price;
            }

            // ✅ حساب الشحن بشكل آمن حتى لو deliveryMethodId = null
            decimal shippingPrice = 0;

            if (!string.IsNullOrEmpty(basket.deliveryMethodId))
            {
                var deliveryMethodId = int.Parse(basket.deliveryMethodId);

                var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                    .GetByIdAsync(deliveryMethodId)
                                    ?? throw new DeliveryMethodNotFoundException(deliveryMethodId);

                shippingPrice = deliveryMethod.Price;
                basket.shippingPrice = shippingPrice.ToString("0.00");
            }
            else
            {
                // لو مفيش طريقة شحن نخلي السعر 0
                basket.shippingPrice = "0.00";
            }

            // حساب المبلغ بالـ سنت
            var basketAmount = (basket.Items.Sum(item => item.Quantity * item.Price) + shippingPrice) * 100;
            var basketAmountLong = (long)basketAmount;

            var paymentService = new PaymentIntentService();

            if (basket.paymentIntentId is null)
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = basketAmountLong,
                    Currency = "USD",
                    PaymentMethodTypes = new List<string> { "card" }
                };
                var paymentIntent = await paymentService.CreateAsync(options);
                basket.paymentIntentId = paymentIntent.Id;
                basket.clientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions() { Amount = basketAmountLong };
                await paymentService.UpdateAsync(basket.paymentIntentId, options);
            }

            await _busketRepository.CreateOrUpdateBasketAsync(basket);

            return _mapper.Map<BasketDto>(basket);
        }
    }
}
