using Orders.Messages.Order;

namespace OrdersBook.Services
{
    public interface IOrderService
    {
        Task<int> CreateOrder(CreateOrderMessage body);
    }
}