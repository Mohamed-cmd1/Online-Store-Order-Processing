using System;
using System.Collections.Generic;
using System.Drawing;
using static System.Net.WebRequestMethods;

namespace Online_Store_Order_Processing
{


    public class ProductCatalog
    {
        //Starter Code: Data Models & Product Catalog
        public static List<Product> GetCatalog()
        {
            return new()
            {
                new Product { Id = 1, Name = "Laptop",       Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone",        Category = "Electronics", Price = 800,  Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt",      Category = "Clothing",    Price = 30,   Stock = 100 },
                new Product { Id = 4, Name = "Jeans",        Category = "Clothing",    Price = 60,   Stock = 50 },
                new Product { Id = 5, Name = "Chocolate",    Category = "Food",        Price = 5,    Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food",        Price = 15,   Stock = 80 },
                new Product { Id = 7, Name = "C# Book",      Category = "Books",       Price = 45,   Stock = 30 },
                new Product { Id = 8, Name = "Novel",        Category = "Books",       Price = 20,   Stock = 60 },
                new Product { Id = 9, Name = "Headphones",   Category = "Electronics", Price = 150,  Stock = 40 } 
            };
        }



#region  Task 01 : Smart Product Search
        // Func<Product, bool>: the filter takes a Product and RETURNS a bool
        
        public static List<Product> SearchProducts(
            List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new();

            foreach (Product p in products)
            {
                if (condition(p))
                    result.Add(p);
            }

            return result;
        }
        // Action<Product>: the caller decides what to DO with each product to print it
        public static void PrintResults(string title, List<Product> products)
        {
            Console.WriteLine($"\n{title}:");
            foreach (var p in products)
                Console.WriteLine($" {p.Name} ({p.Category}) - ${p.Price}, stock: {p.Stock}");
        }
        #endregion




  
#region Task 03 : Custom Report Generator
        //3.1  Print Reports
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product p in products)
                action(p);
        }
        // 3.2. Transform Products
        // Func<Product, TResult>: converts each Product into a new value (a string here),
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
        {
            List<TResult> result = new();

            foreach (Product p in products)
                result.Add(transform(p));

            return result;
        }
        // 3.3. Filter Products

        // Predicate<Product>
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();

            foreach (Product p in products)
            {
                if (condition(p))
                    result.Add(p);
            }

            return result;
        }
    }
}
   #endregion