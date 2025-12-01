using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Customer: BaseEntity
    {
        public string Name { get; set; }       
        public List<Order> Orders { get; set; } = new();
    }
}
