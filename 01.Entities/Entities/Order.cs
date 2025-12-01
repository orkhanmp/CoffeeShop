using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Order: BaseEntity
    {                     
        public int CustomerId { get; set; }       
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new ();
    }
}
