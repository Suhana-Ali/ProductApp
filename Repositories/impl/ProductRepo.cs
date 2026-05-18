using ProductApp.Models;
using ProductApp.Databases;
using ProductApp.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Repositories.impl
{
    public class ProductRepo : IProductRepo
    {
        private readonly ProductDb _db;

        public ProductRepo(ProductDb db)
        {
            _db = db;
        }



        public string AddProduct(Product product)
        {
            _db.Products.Add(product);
            return "Product added successfully";
        }

        public string DeleteProduct(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                throw new ProductNotFoundException($"Product with id {id} not found");
            }

            _db.Products.Remove(product);
            return $"Product with id {id} deleted successfully";
        }

        public List<Product> GetAll()
        {
            return _db.Products.ToList();
        }

        public Product GetById(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                throw new ProductNotFoundException($"Product with id {id} not found");
            }

            return product;
        }

        public string UpdateProduct(int id, Product product)
        {
            var existingProduct = _db.Products.FirstOrDefault(p => p.Id == id);

            if (existingProduct is null)
            {
                throw new ProductNotFoundException($"Product with id {id} not found");
            }

            existingProduct.Name = product.Name;
            existingProduct.Category = product.Category;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;

            return $"Product with id {id} updated successfully";
        }
    }
}

