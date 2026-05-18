using ProductApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Repositories
{
    public interface IProductRepo
    {
        List<Product> GetAll();
        Product GetById(int id);
        string AddProduct(Product product);
        string UpdateProduct(int id, Product product);
        string DeleteProduct(int id);
    }
}
