using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorSports.Models;
using RazorSports.Data;

namespace RazorSports.Controllers;

public class PlayersController : Controller
{
    private readonly ApplicationDbContext _context;

    public PlayersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Players
    public async Task<IActionResult> Index()
    {
        return View(await _context.Players!.ToListAsync());
    }

    // GET: Players/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var player = await _context.Players!.FirstOrDefaultAsync(m => m.PlayerId == id);
        if (player is null)
        {
            return NotFound();
        }

        return View(player);
    }

    // GET: Players/Create
    public IActionResult Create()
    {
        ViewData["TeamName"] = new SelectList(_context.Teams, "TeamName", "TeamName");
        return View();
    }

    // POST: Players/Create
    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PlayerId,FirstName,LastName,Position,TeamName")] Player player)
    {
        if (!ModelState.IsValid)
        {
            ViewData["TeamName"] = new SelectList(_context.Teams, "TeamName", "TeamName", player.TeamName);
            return View(player);
        }

        _context.Players!.Add(player);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Players/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var player = await _context.Players!.FirstOrDefaultAsync(m => m.PlayerId == id);
        if (player is null)
        {
            return NotFound();
        }

        ViewData["TeamName"] = new SelectList(_context.Teams, "TeamName", "TeamName", player.TeamName);
        return View(player);
    }

    // POST: Players/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("PlayerId,FirstName,LastName,Position,TeamName")] Player player)
    {
        if (id != player.PlayerId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["TeamName"] = new SelectList(_context.Teams, "TeamName", "TeamName", player.TeamName);
            return View(player);
        }

        _context.Attach(player).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PlayerExists(player.PlayerId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Players/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var player = await _context.Players!.FirstOrDefaultAsync(m => m.PlayerId == id);
        if (player is null)
        {
            return NotFound();
        }

        return View(player);
    }

    // POST: Players/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var player = await _context.Players!.FindAsync(id);
        if (player != null)
        {
            _context.Players!.Remove(player);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool PlayerExists(int id)
    {
        return _context.Players!.Any(e => e.PlayerId == id);
    }
}
