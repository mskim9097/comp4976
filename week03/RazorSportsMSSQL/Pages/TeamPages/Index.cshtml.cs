using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorSports.Models;
using RazorSports.Data;

namespace RazorSports.Pages.TeamPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Team> MyTeams { get; set; } = default!;

    public async Task OnGetAsync()
    {
        MyTeams = await _context.Teams!.ToListAsync();
    }
}
