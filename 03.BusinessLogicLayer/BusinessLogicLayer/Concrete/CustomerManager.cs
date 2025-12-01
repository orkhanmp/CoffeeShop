using BusinessLogicLayer.Abstract;
using BusinessLogicLayer.Extension;
using BusinessLogicLayer.Validation;
using Core.BusinessCheck;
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
    public class CustomerManager: ICustomerService
    {
        private readonly ICustomerDAL customerDAL;

        public CustomerManager()
        {
            customerDAL = new CustomerDAL();
        }
        public IResult AddCustomer(Customer customer)
        {
            var validationValidator = new CustomerValidation();
            var validationResult = validationValidator.Validate(customer);

            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());           


            customerDAL.Add(customer);
            return new SuccessResult("Customer added successfully.");

        }

        public IResult DeleteCustomer(int id)
        {
            var dataId = customerDAL.Get(x => x.Id == id);

            if (dataId is not null)
            {
                dataId.Deleted = id;
                customerDAL.Update(dataId);
                return new SuccessResult("Customer deleted successfully.");
            }

            return new ErrorResult("Customer not found.");

        }

        public IDataResult<Customer> Get(int id)
        {
            var customer = customerDAL.Get(p => p.Id == id);
            return new SuccessDataResult<Customer>(customer);

        }

        public IDataResult<List<Customer>> GetAll()
        {
            var customers = customerDAL.GetAll();
            return new SuccessDataResult<List<Customer>>(customers);

        }

        public IResult UpdateCustomer(Customer customer)
        {
            var validationValidator = new CustomerValidation();
            var validationResult = validationValidator.Validate(customer);

            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());

            customerDAL.Update(customer);
            return new SuccessResult("Customer updated successfully.");

        }
    }
}
