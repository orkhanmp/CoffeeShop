using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public int Deleted { get; set; }
        public DateTime  Created { get; set; } = DateTime.Now;
    }
}
