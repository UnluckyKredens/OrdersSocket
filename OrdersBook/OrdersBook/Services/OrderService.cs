using MassTransit;
using Orders.Messages.Order;
using OrdersBook.Domain.Entities;
using OrdersBook.Repositories;

namespace OrdersBook.Services
{
    public class OrderService(IOrderRepository orderRepository, IPublishEndpoint publish) : IOrderService
    {
        private readonly IOrderRepository _orderRepository = orderRepository;
        private readonly IPublishEndpoint _publish = publish;
        public async Task<int> CreateOrder(CreateOrderMessage body)
        {
            var newOrder = new Order
            {
                Author = body.Author,
                Description = body.Description,
                Dishes = body.Dishes,
                CreatedAt = DateTime.UtcNow,
                Status = body.Status,
            };

            var Id = await _orderRepository.CreateOrder(newOrder);
            await _publish.Publish(body);
            return Id;
        }
    }
}
