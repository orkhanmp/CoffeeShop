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
    public class CustomerManager: ICustomerService
    {
        private readonly ICustomerDAL customerDAL;

        public CustomerManager()
        {
            customerDAL = new CustomerDAL();
        }
        public IResult AddCustomer(Customer customer)
        {
            customerDAL.Add(customer);
            return new SuccessResult("Customer added successfully.");

        }

        public IResult DeleteCustomer(int id)
        {
            customerDAL.Delete(new Customer { Id = id });
            return new SuccessResult("Customer deleted successfully.");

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
            customerDAL.Update(customer);
            return new SuccessResult("Customer updated successfully.");

        }
    }
}
