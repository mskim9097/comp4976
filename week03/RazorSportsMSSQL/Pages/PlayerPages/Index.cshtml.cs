using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorSports.Models;
using RazorSports.Data;

namespace RazorSports.Pages.PlayerPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Player> Player { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Player = await _context.Players!.ToListAsync();
    }
}
