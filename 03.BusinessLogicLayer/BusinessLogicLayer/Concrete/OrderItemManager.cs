using BusinessLogicLayer.Abstract;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Concrete
{
    public class OrderItemManager: IOrderItemService
    {
        private readonly IOrderItemDAL orderItemDAL;

        public OrderItemManager()
        {
            orderItemDAL = new OrderItemDAL();
        }
        public IResult AddOrderItem(OrderItem orderItem)
        {
            orderItemDAL.Add(orderItem);
            return new SuccessResult("OrderItem added successfully.");

        }

        public IResult DeleteOrderItem(int id)
        {
            orderItemDAL.Delete(new OrderItem { Id = id });
            return new SuccessResult("OrderItem deleted successfully.");

        }

        public IDataResult<OrderItem> Get(int id)
        {
            var orderItem = orderItemDAL.Get(p => p.Id == id);
            return new SuccessDataResult<OrderItem>(orderItem);

        }

        public IDataResult<List<OrderItem>> GetAll()
        {
            var orderItem = orderItemDAL.GetAll();
            return new SuccessDataResult<List<OrderItem>>(orderItem);

        }

        public IResult UpdateOrderItem(OrderItem orderItem)
        {
            orderItemDAL.Update(orderItem);
            return new SuccessResult("OrderItem updated successfully.");

        }
    }
}
