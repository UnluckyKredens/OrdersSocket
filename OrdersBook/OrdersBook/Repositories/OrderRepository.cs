using Orders.Messages.Order;
using OrdersBook.Data;
using OrdersBook.Domain.Entities;

namespace OrdersBook.Repositories
{
    public class OrderRepository(IMapperSession session) : IOrderRepository
    {
        private readonly IMapperSession _session = session;
        public async Task<int> CreateOrder(Order body)
        {
            _session.BeginTransaction();
            await _session.Save(body);
            await _session.Commit();
            _session.CloseTransaction();

            return body.Id;

        }
    }
}
