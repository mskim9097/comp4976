using System;
using HealthAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthAPI.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<HealthAPI.Models.Patient> Patient { get; set; } = default!;
    public ApplicationDbContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Ailment>().ToTable("Ailment");
        builder.Entity<Medication>().ToTable("Medication");
        builder.Entity<Patient>().ToTable("Patient");

        builder.Entity<Patient>().HasData(SeedData.GetPatients());
        builder.Entity<Medication>().HasData(SeedData.GetMedication());
        builder.Entity<Ailment>().HasData(SeedData.GetAilments());
    }

    public DbSet<Ailment>? Ailments { get; set; }
    public DbSet<Medication>? Medications { get; set; }
    public DbSet<Patient>? Patients { get; set; }
}

