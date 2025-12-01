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
    public class OrderManager: IOrderService
    {
        private readonly IOrderDAL orderDAL;

        public OrderManager()
        {
            orderDAL = new OrderDAL();
        }
        public IResult AddOrder(Order order)
        {
            orderDAL.Add(order);
            return new SuccessResult("Order added successfully.");

        }

        public IResult DeleteOrder(int id)
        {
            orderDAL.Delete(new Order { Id = id });
            return new SuccessResult("Order deleted successfully.");

        }

        public IDataResult<Order> Get(int id)
        {
            var order = orderDAL.Get(p => p.Id == id);
            return new SuccessDataResult<Order>(order);

        }

        public IDataResult<List<Order>> GetAll()
        {
            var order = orderDAL.GetAll();
            return new SuccessDataResult<List<Order>>(order);

        }

        public IResult UpdateOrder(Order order)
        {
            orderDAL.Update(order);
            return new SuccessResult("Order updated successfully.");

        }
    }
}
