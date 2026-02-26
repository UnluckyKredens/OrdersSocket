using System;
using System.Collections.Generic;
using System.Text;

namespace OrdersBook.Domain.Entities
{
    public class Order
    {
        public virtual int Id { get; set; }
        public virtual required string Author { get; set; }
        public virtual required IList<string> Dishes { get; set; }

        public virtual string? Description { get; set; }

        public virtual DateTime CreatedAt { get; set; }
        public virtual required string Status { get; set; }
    }
}
