using EfDemo.NW;

NorthwindContext context = new();

GetAllCategories();

void GetAllCategories()
{
    var data = context.Categories;

    foreach (var c in data)
    {
        Console.WriteLine($"{c.CategoryId}\t{c.CategoryName}\t{c.Description}");
    }
    Console.WriteLine("==============================");
}
