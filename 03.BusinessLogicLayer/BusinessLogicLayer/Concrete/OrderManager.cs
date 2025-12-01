using BusinessLogicLayer.Abstract;
using BusinessLogicLayer.Extension;
using BusinessLogicLayer.Validation;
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
            var validationValidator = new OrderValidation();
            var validationResult = validationValidator.Validate(order);
            if (!validationResult.IsValid)
                 return new ErrorResult(validationResult.Errors.FluentErrorString());
            
            orderDAL.Add(order);
            return new SuccessResult("Order added successfully.");

        }

        public IResult DeleteOrder(int id)
        {
            var dataId = orderDAL.Get(x => x.Id == id);
            if (dataId is not null)
            {
                dataId.Deleted = id;
                orderDAL.Update(dataId);
                return new SuccessResult("Order deleted successfully.");
            }

            return new ErrorResult("Order not found.");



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
            var validationValidator = new OrderValidation();
            var validationResult = validationValidator.Validate(order);
            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());

            orderDAL.Update(order);
            return new SuccessResult("Order updated successfully.");

        }
    }
}
