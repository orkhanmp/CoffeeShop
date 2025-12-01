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
    public class OrderItemManager: IOrderItemService
    {
        private readonly IOrderItemDAL orderItemDAL;

        public OrderItemManager()
        {
            orderItemDAL = new OrderItemDAL();
        }
        public IResult AddOrderItem(OrderItem orderItem)
        {
            var validationValidator = new OrderItemValidation();
            var validationResult = validationValidator.Validate(orderItem);
            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());

            orderItemDAL.Add(orderItem);
            return new SuccessResult("OrderItem added successfully.");

        }

        public IResult DeleteOrderItem(int id)
        {
            
            var dataId = orderItemDAL.Get(x => x.Id == id);
            if (dataId is not null)
            {
                dataId.Deleted = id;
                orderItemDAL.Update(dataId);
                return new SuccessResult("OrderItem deleted successfully.");
            }
            return new ErrorResult("OrderItem not found.");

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
            var validationValidator = new OrderItemValidation();
            var validationResult = validationValidator.Validate(orderItem);
            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());

            orderItemDAL.Update(orderItem);
            return new SuccessResult("OrderItem updated successfully.");

        }
    }
}
