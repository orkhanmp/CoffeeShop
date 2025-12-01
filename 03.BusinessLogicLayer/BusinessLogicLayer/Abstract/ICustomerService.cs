using Core.Result.Abstract;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Abstract
{
    internal interface ICustomerService
    {
        IResult AddCustomer(Customer customer);
        IResult DeleteCustomer(int id);
        IResult UpdateCustomer(Customer customer);
        IDataResult<List<Customer>> GetAll();
        IDataResult<Customer> Get(int id);
    }
}
