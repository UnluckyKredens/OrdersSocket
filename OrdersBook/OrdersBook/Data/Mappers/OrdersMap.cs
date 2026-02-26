using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;
using OrdersBook.Domain.Entities;

namespace OrdersBook.Data.Mappers
{
    public class OrdersMap : ClassMapping<Order>
    {
        public OrdersMap()
        {
            Table("Orders");

            Id(x => x.Id, m =>
            {
                m.Column("Id");
                m.Generator(Generators.Identity); // albo Identity jeśli int
            });

            Property(x => x.Author, m =>
            {
                m.Column("Author");
                m.Length(200);
                m.NotNullable(true);
            });

            Property(x => x.Description, m =>
            {
                m.Column("Description");
                m.Length(1000);
            });

            Property(x => x.CreatedAt, m =>
            {
                m.Column("CreatedAt");
                m.NotNullable(true);
            });

            Property(x => x.Status, m =>
            {
                m.Column("Status");
                m.Length(100);
            });

            Bag(x => x.Dishes, m =>
            {
            });
        }
    }
}
