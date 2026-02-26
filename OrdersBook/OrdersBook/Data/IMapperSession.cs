using OrdersBook.Domain.Entities;

namespace OrdersBook.Data
{
    public interface IMapperSession
    {
        void BeginTransaction();
        Task Commit();
        Task Rollback();
        void CloseTransaction();
        Task Save(Order entity);
        Task Delete(Order entity);

        IQueryable<Order> Orders { get; }
    }
}
