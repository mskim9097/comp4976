using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RazorSports.Models;
using RazorSports.Data;

namespace RazorSports.Controllers;

public class TeamsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TeamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Teams
    public async Task<IActionResult> Index()
    {
        return View(await _context.Teams!.ToListAsync());
    }

    // GET: Teams/Details/5
    public async Task<IActionResult> Details(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var team = await _context.Teams!.FirstOrDefaultAsync(m => m.TeamName == id);
        if (team is null)
        {
            return NotFound();
        }

        return View(team);
    }

    // GET: Teams/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Teams/Create
    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TeamName,City,Country,HomeStadium")] Team team)
    {
        if (!ModelState.IsValid)
        {
            return View(team);
        }

        _context.Teams!.Add(team);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Teams/Edit/5
    public async Task<IActionResult> Edit(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var team = await _context.Teams!.FirstOrDefaultAsync(m => m.TeamName == id);
        if (team is null)
        {
            return NotFound();
        }

        return View(team);
    }

    // POST: Teams/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("TeamName,City,Country,HomeStadium")] Team team)
    {
        if (id != team.TeamName)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(team);
        }

        _context.Attach(team).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TeamExists(team.TeamName))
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

    // GET: Teams/Delete/5
    public async Task<IActionResult> Delete(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var team = await _context.Teams!.FirstOrDefaultAsync(m => m.TeamName == id);
        if (team is null)
        {
            return NotFound();
        }

        return View(team);
    }

    // POST: Teams/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var team = await _context.Teams!.FindAsync(id);
        if (team != null)
        {
            _context.Teams!.Remove(team);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TeamExists(string? id)
    {
        return _context.Teams!.Any(e => e.TeamName == id);
    }
}
