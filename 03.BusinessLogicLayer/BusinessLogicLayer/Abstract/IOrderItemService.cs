using Core.Result.Abstract;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Abstract
{
    internal interface IOrderItemService
    {
        IResult AddOrderItem(OrderItem orderItem);
        IResult DeleteOrderItem(int id);
        IResult UpdateOrderItem(OrderItem orderItem);
        IDataResult<List<OrderItem>> GetAll();
        IDataResult<OrderItem> Get(int id);
    }
}
