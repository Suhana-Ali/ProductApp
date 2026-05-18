using ProductApp.Models;
using ProductApp.Repositories;
using ProductApp.Repositories.impl;
using ProductApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Services.impl
{
    public class ProductService : IProductService
    {
        private IProductRepo _repo;
        public ProductService(IProductRepo repo)
        {
            _repo = repo;
        }

        public string AddProduct(Product product)
        {
            return _repo.AddProduct(product);
        }

        public string DeleteProduct(int id)
        {
            return _repo.DeleteProduct(id);
        }

        public List<Product> GetAll()
        {
            return _repo.GetAll();
        }

        public Product GetById(int id)
        {
            return _repo.GetById(id);
        }

        public string UpdateProduct(int id, Product product)
        {
            return _repo.UpdateProduct(id, product);
        }
    }
}
