using Core.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.DataContext;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Concrete
{
    public class OrderItemDAL: BaseRepository<OrderItem, ApplicationDbContext>, IOrderItemDAL
    {
    }
}
