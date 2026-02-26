using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Orders.Messages.Order;
using OrdersBook.Domain.Entities;
using System.Text.Json;

namespace OrdersNotifications.Consumers.Orders
{
    public class CreateOrderConsumer(IHubContext<OrdersHub> hub) : IConsumer<CreateOrderMessage>
    {
        private readonly IHubContext<OrdersHub> _hub = hub;
        public async Task Consume(ConsumeContext<CreateOrderMessage> context)
        {
            Console.WriteLine("Order Created");

            var body = context.Message;

            var order = new Order
            {
                Id = body.Id ?? -1,
                Author = body.Author,
                Description = body.Description,
                Dishes = body.Dishes,
                Status = body.Status,
            };
            var json = JsonSerializer.Serialize(order);
            await _hub.Clients.All.SendAsync("OrderCreated", json);

        }
    }
}
