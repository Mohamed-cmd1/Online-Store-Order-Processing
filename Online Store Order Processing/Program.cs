using Online_Store_Order_Processing;
using System.Drawing;
using System.Security.Cryptography;



#region Task 01 : Smart Product Search
List<Product> catalog = ProductCatalog.GetCatalog();
// 1. All Electronics products
var electronics = ProductCatalog.SearchProducts(catalog, p => p.Category == "Electronics");
ProductCatalog.PrintResults("1. Electronics products", electronics);

// 2. Products cheaper than $50 
var cheap = ProductCatalog.SearchProducts(catalog, p => p.Price < 50);
ProductCatalog.PrintResults("2. Products cheaper than $50", cheap);

// 3. Products in stock (Stock > 0)
var inStock = ProductCatalog.SearchProducts(catalog, p => p.Stock > 0);
ProductCatalog.PrintResults("3. Products in stock", inStock);

// 4. Clothing products under $100
var clothingUnder100 = ProductCatalog.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
ProductCatalog.PrintResults("4. Clothing under $100", clothingUnder100);

#endregion


#region Task 03 : Custom Report Generator
//3.1  Print Reports
Console.WriteLine("\nShort Report:");
ProductCatalog.PrintReport(
    catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

Console.WriteLine("\nDetailed Report:");
ProductCatalog.PrintReport(
    catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

//3.2.Transform Products
Console.WriteLine("\nSummary List:");
List<string> summaries = ProductCatalog.TransformProducts(
    catalog, p => $"{p.Name} (${p.Price})");
foreach (string s in summaries)
    Console.WriteLine(s);

Console.WriteLine("\nPrice Label:");
List<string> labels = ProductCatalog.TransformProducts(
    catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
for (int i = 0; i < catalog.Count; i++)
    Console.WriteLine($"{catalog[i].Name}: {labels[i]}");

//3.3.Filter Products
Console.WriteLine("Low-Stock Alert:");
List<Product> lowStock = ProductCatalog.FilterProducts(catalog, p => p.Stock < 20);
foreach (Product p in lowStock)
    Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
#endregion