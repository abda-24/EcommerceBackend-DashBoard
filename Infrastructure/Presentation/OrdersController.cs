using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.OrderDtos;
using System.Security.Claims;

namespace Presentation
{
    public class OrdersController(IServiceManger _serviceManger):BaseController
    {
        
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder( OrderDto orderDto)
        {
            var order = await _serviceManger.OrderService.CreateOrderAsync(orderDto, GetEmailFromToken());
            return Ok(order);
        }

        [HttpGet("DeliveryMetode")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethod()
        {
            var DeliveryMethod = await _serviceManger.OrderService.GetDeliveryMethodsAsync();
            return Ok(DeliveryMethod);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>>GetAllOrders()
        {
            var orders = await _serviceManger.OrderService.GetAllOrdersAsync(GetEmailFromToken());
            return Ok(orders);
        }
        [Authorize]
        [HttpGet("{Id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>>GetOrderById(Guid id)
        {
            var Order = await _serviceManger.OrderService.GetOrderByIdAsync(id);
            return Ok(Order);
        }


    }
}
