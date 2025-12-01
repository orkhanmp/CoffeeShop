using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Order: BaseEntity
    {   
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int CustomerId { get; set; }       
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new ();
    }
}
