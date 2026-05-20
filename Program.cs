using System;
using System.Linq;
using EF_Core; 

using (var context = new AppDbContext())
{
    Console.WriteLine("Adding a new product...");

    var newProduct = new Product { Name = "Gaming Mouse", Price = 45.50m };

    context.Products.Add(newProduct); 
    context.SaveChanges();            

    Console.WriteLine("Successfully added to database!");


    Console.WriteLine("\nReading products from database (Price > $40):");

    var expensiveProducts = context.Products
                                   .Where(p => p.Price > 40)
                                   .ToList();

    foreach (var product in expensiveProducts)
    {
        Console.WriteLine($"ID: {product.Id} | Name: {product.Name} | Price: ${product.Price}");
    }
}