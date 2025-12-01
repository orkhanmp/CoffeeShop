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
    public class ProductManager : IProductService
    {
        private readonly IProductDAL productDAL;

        public ProductManager()
        {
            productDAL = new ProductDAL();
        }
        public IResult AddProduct(Product product)
        {
            var validationValidator = new ProductValidation();
            var validationResult = validationValidator.Validate(product);

            if (!validationResult.IsValid)
            return new ErrorResult(validationResult.Errors.FluentErrorString());

            productDAL.Add(product);
            return new SuccessResult("Product added successfully.");

        }       

        public IResult DeleteProduct(int id)
        {
            var dataId = productDAL.Get(x => x.Id == id);

            if (dataId is not null)
            {
                dataId.Deleted = id;
                productDAL.Update(dataId);
                return new SuccessResult("Product deleted successfully.");
            }

            return new ErrorResult("Product not found.");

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
            var validationValidator = new ProductValidation();
            var validationResult = validationValidator.Validate(product);
            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());

            productDAL.Update(product);
            return new SuccessResult("Product updated successfully.");

        }

        

    }
}
