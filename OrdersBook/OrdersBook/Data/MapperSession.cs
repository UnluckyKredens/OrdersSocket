using NHibernate;
using OrdersBook.Domain.Entities;

namespace OrdersBook.Data
{
    public class MapperSession(NHibernate.ISession session) : IMapperSession
    {
        private readonly NHibernate.ISession _session = session;
        private ITransaction? _transaction;
        public IQueryable<Order> Orders => _session.Query<Order>();

        public void BeginTransaction()
        {
            _transaction = _session.BeginTransaction();
        }

        public async Task Commit()
        {
            await _transaction.CommitAsync();
        }

        public async Task Rollback()
        {
            await _transaction.RollbackAsync();
        }

        public void CloseTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public async Task Save(Order entity)
        {
            await _session.SaveOrUpdateAsync(entity);
        }

        public async Task Delete(Order entity)
        {
            await _session.DeleteAsync(entity);
        }
    }
}
