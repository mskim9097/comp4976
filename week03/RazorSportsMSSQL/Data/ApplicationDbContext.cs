using Microsoft.EntityFrameworkCore;
using RazorSports.Models;

namespace RazorSports.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Seed();
    }

    public DbSet<Team>? Teams { get; set; }
    public DbSet<Player>? Players { get; set; }
}