using Core.Result.Abstract;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Abstract
{
    internal interface IOrderService
    {
        IResult AddOrder(Order order);
        IResult DeleteOrder(int id);
        IResult UpdateOrder(Order order);
        IDataResult<List<Order>> GetAll();
        IDataResult<Order> Get(int id);
    }
}
