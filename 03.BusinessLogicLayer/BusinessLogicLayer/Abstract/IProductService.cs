using Core.Result.Abstract;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Abstract
{
    public interface IProductService
    {
        IResult AddProduct(Product product);
        IResult DeleteProduct(int id);
        IResult UpdateProduct(Product product);
        IDataResult<List<Product>> GetAll();
        IDataResult<Product> Get(int id);        
    }
}
