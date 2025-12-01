using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Product: BaseEntity
    {
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }

       
        public List<OrderItem> OrderItems { get; set; } = new ();
    }
}
