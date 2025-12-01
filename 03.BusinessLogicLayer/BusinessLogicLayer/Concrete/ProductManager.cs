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
    public class ProductManager : IProductService
    {
        private readonly IProductDAL productDAL;

        public ProductManager()
        {
            productDAL = new ProductDAL();
        }
        public IResult AddProduct(Product product)
        {
            productDAL.Add(product);
            return new SuccessResult("Product added successfully.");

        }       

        public IResult DeleteProduct(int id)
        {
            productDAL.Delete(new Product { Id = id });
            return new SuccessResult("Product deleted successfully.");

        }

        public IDataResult<Product> Get(int id)
        {
            var product = productDAL.Get(p => p.Id == id);
            return new SuccessDataResult<Product>(product);

        }

        public IDataResult<List<Product>> GetAll()
        {
            var products = productDAL.GetAll();
            return new SuccessDataResult<List<Product>>(products);

        }

        public IResult UpdateProduct(Product product)
        {
            productDAL.Update(product);
            return new SuccessResult("Product updated successfully.");

        }
    }
}
