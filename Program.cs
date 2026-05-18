using Microsoft.Extensions.DependencyInjection;
using ProductApp.Databases;
using ProductApp.Exceptions;
using ProductApp.Models;
using ProductApp.Services;
using ProductApp.Services.impl;
using ProductApp.Repositories;
using ProductApp.Repositories.impl;

var services = new ServiceCollection();
services.AddSingleton<ProductDb>();
services.AddScoped<IProductService, ProductService>();
services.AddScoped<IProductRepo, ProductRepo>();
var provider = services.BuildServiceProvider();

IProductService service = provider.GetRequiredService<IProductService>();
while (true)
{
    Console.WriteLine("1. Display All Products");
    Console.WriteLine("2. Get Product BY Id");
    Console.WriteLine("3. Add Product");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("6. Exit");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            var products = service.GetAll();
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
            Console.WriteLine();
            break;

        case 2:
            try
            {
                Console.Write("Enter Product Id: ");
                int id = Convert.ToInt32(Console.ReadLine());

                var product = service.GetById(id);
                Console.WriteLine(product);
                Console.WriteLine();
            }
            catch (ProductNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
            }
            break;

        case 3:
            Product prod = new Product();

            Console.WriteLine("Enter Product Id:");
            prod.Id = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Product Name:");
            prod.Name = Console.ReadLine()!;

            Console.WriteLine("Enter Category:");
            prod.Category = Console.ReadLine()!;

            Console.WriteLine("Enter Price:");
            prod.Price = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter Quantity:");
            prod.Quantity = Convert.ToInt32(Console.ReadLine());

            var result = service.AddProduct(prod);
            Console.WriteLine(result);
            Console.WriteLine();
            break;

        case 4:
            try
            {
                Console.Write("Enter Product Id to Update: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Product updateProd = new Product();

                Console.WriteLine("Enter New Name:");
                updateProd.Name = Console.ReadLine()!;

                Console.WriteLine("Enter New Category:");
                updateProd.Category = Console.ReadLine()!;

                Console.WriteLine("Enter New Price:");
                updateProd.Price = Convert.ToDecimal(Console.ReadLine());

                Console.WriteLine("Enter New Quantity:");
                updateProd.Quantity = Convert.ToInt32(Console.ReadLine());

                result = service.UpdateProduct(id, updateProd);
                Console.WriteLine(result);
                Console.WriteLine();
            }
            catch (ProductNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
            }
            break;

        case 5:
            try
            {
                Console.Write("Enter Product Id: ");
                int id = Convert.ToInt32(Console.ReadLine());

                result = service.DeleteProduct(id);
                Console.WriteLine(result);
                Console.WriteLine();
            }
            catch (ProductNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
            }
            break;

        case 6:
            return;
    }
}