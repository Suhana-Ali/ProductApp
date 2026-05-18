using ProductApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Databases
{
    public class ProductDb
    {
        public readonly List<Product> Products = new List<Product>
        {
            new Product{Id=1, Name="Laptop", Category="Electronics", Price=75000, Quantity=10},
            new Product{Id=2, Name="Phone", Category="Electronics", Price=30000, Quantity=25},
            new Product{Id=3, Name="Chair", Category="Furniture", Price=5000, Quantity=15},
            new Product{Id=4, Name="Table", Category="Furniture", Price=12000, Quantity=8}
        };
    }
}
