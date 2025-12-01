using Core.Abstract;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Abstract
{
    public interface IProductDAL : IBaseRepository<Product>
    {
        bool Any(Func<object, bool> value);
    }
}
