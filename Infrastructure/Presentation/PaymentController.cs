using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.BusketDto;

namespace Presentation
{
    public class PaymentController(IServiceManger _serviceManger):BaseController
    {
        [HttpPost("{BasketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketPaymentIntent
(string BasketId)
        {
            var basket =await _serviceManger.paymentService.CreateOrUpdatePaymentIntenAsync(BasketId);
            return Ok(basket);
        }
    }
}
