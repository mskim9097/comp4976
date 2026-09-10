using EfDemo.NW;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotnetRocksWeb.Pages;

public class NorthwindModel(NorthwindContext context) : PageModel
{
    public record CategoryRow(int Id, string Name, string? Description, int ProductCount);
    public record ProductRow(int Id, string Name, string? CategoryName,
        decimal? UnitPrice, short? UnitsInStock, bool Discontinued);

    public List<CategoryRow> Categories { get; private set; } = [];
    public List<ProductRow> Products { get; private set; } = [];
    public string? DbError { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            Categories = await context.Categories
                .OrderBy(c => c.CategoryId)
                .Select(c => new CategoryRow(
                    c.CategoryId, c.CategoryName, c.Description, c.Products.Count))
                .ToListAsync();

            Products = await context.Products
                .OrderBy(p => p.ProductId)
                .Select(p => new ProductRow(
                    p.ProductId, p.ProductName,
                    p.Category != null ? p.Category.CategoryName : null,
                    p.UnitPrice, p.UnitsInStock, p.Discontinued))
                .ToListAsync();
        }
        catch (Exception ex)
        {
            DbError = ex.Message;
        }
    }
}
