using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orders.Messages.Order;
using OrdersBook.Services;

namespace OrdersBook.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService orderService) : ControllerBase
    {
        private readonly IOrderService _orderService = orderService;

        [HttpPost("create")]
        public ActionResult CreateOrder(CreateOrderMessage body)
        {
            var orderId = _orderService.CreateOrder(body);
            return Ok(new { OrderId = orderId});
        }
    }
}
