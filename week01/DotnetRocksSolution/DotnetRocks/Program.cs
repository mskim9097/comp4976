using Bcit;
using EfDemo.NW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

/*
Student john = new();
john.ID = 1;
john.FirstName = "John";
john.LastName = "Doe";
john.School = "BCIT";
john.StartDate = new DateTime(2020, 9, 1);

Console.WriteLine(john);

Student jane = new()
{
    ID = 2,
    FirstName = "Jane",
    LastName = "Doe",
    School = "SFU",
    StartDate = new DateTime(2021, 9, 1)
};
Console.WriteLine(jane);

Console.WriteLine("Celsius to Fahrenheit: 0°C = " + DotnetRocksLibrary.TemperatureConverter.CelsiusToFahrenheit(0) + "°F");
*/

IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables()
    .Build();

string connectionString = configuration.GetConnectionString("Northwind")
    ?? throw new InvalidOperationException(
        "The Northwind connection string is missing from configuration.");

DbContextOptions<NorthwindContext> options = new DbContextOptionsBuilder<NorthwindContext>()
    .UseSqlServer(connectionString)
    .Options;

NorthwindContext context = new(options);

InsertCategory("FRUIT", "Pineapple");
// UpdateCategory(9, "FRUIT", "Banana");
// DeleteCategory(9);

GetAllCategories();

// GetAllCategoriesQuerySyntax();
// GetProducts();
// GetProductCountByCategory();


void GetAllCategories()
{
    var data = context.Categories
    // .Where(c => c.CategoryName.StartsWith("s"));
    .OrderByDescending(c => c.CategoryName)
    .Select (c => new
    {
        ID = c.CategoryId,
        Name = c.CategoryName,
        c.Description
    });

    Console.WriteLine(data.ToQueryString());

    foreach (var c in data)
    {
        Console.WriteLine($"{c.ID}\t{c.Name}\t{c.Description}");
    }
    Console.WriteLine("==============================");
}

void GetAllCategoriesQuerySyntax()
{
    var data = from c in context.Categories
               orderby c.CategoryName descending
               select c;

    // select * from Categories order by CategoryName desc

    foreach (var c in data)
    {
        Console.WriteLine($"{c.CategoryId}\t{c.CategoryName}\t{c.Description}");
    }
    Console.WriteLine("==============================");
}

void GetProducts()
{
    var data = context.Products
    .Include(p => p.Category);

    Console.WriteLine(data.ToQueryString());

    foreach (var p in data)
    {
        Console.WriteLine($"{p.ProductId}\t{p.ProductName}\t{p.Category!.CategoryName}");
    }
    Console.WriteLine("==============================");
}

void GetProductCountByCategory()
{
    var qry = context.Products
       .Include(c => c.Category)
       .GroupBy(p => p.Category!.CategoryName)
       .Select(g => new
       {
           Name = g.Key,
           Count = g.Count()
       })
       .OrderByDescending(cp => cp.Count);

    Console.WriteLine(qry.ToQueryString());
    Console.WriteLine("==========================");

    foreach (var item in qry)
    {
        Console.WriteLine($"{item.Name}\t{item.Count}");
    }
}

void InsertCategory(string name, string description)
{
    var category = new Category
    {
        CategoryName = name,
        Description = description
    };

    context.Categories.Add(category);
    context.SaveChanges();
}

void UpdateCategory(int id, string name, string description)
{
    var category = context.Categories.Find(id);

    if (category != null)
    {
        category.CategoryName = name;
        category.Description = description;
        context.SaveChanges();
    } else
    {
        Console.WriteLine($"Category with ID {id} not found.");
    }
}

void DeleteCategory(int id)
{
    var category = context.Categories.Find(id);

    if (category != null)
    {
        context.Categories.Remove(category);
        context.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Category with ID {id} not found.");
    }
}