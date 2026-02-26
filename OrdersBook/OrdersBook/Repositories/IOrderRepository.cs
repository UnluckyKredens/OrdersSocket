using Orders.Messages.Order;
using OrdersBook.Domain.Entities;

namespace OrdersBook.Repositories
{
    public interface IOrderRepository
    {
        public Task<int> CreateOrder(Order body);
    }
}
