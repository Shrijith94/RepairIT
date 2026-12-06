using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public class RepairDbContext(DbContextOptions<RepairDbContext> options) : DbContext(options)
{
    public DbSet<Reparation> Reparations => Set<Reparation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var reparation = modelBuilder.Entity<Reparation>();
        reparation.ToTable("Reparations");
        reparation.HasKey(r => r.Id);
        reparation.Property(r => r.Description).IsRequired().HasMaxLength(500);
        reparation.Property(r => r.Montant).HasPrecision(10, 2);
        reparation.Property(r => r.Type).HasConversion<string>().HasMaxLength(30);
        reparation.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20);
        reparation.Property(r => r.DateDepot)
            .HasConversion(date => date, date => DateTime.SpecifyKind(date, DateTimeKind.Utc));
        reparation.Property(r => r.DateCloture)
            .HasConversion(date => date, date => date.HasValue ? DateTime.SpecifyKind(date.Value, DateTimeKind.Utc) : null);
    }
}
