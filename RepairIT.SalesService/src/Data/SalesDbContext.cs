using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

public class SalesDbContext(DbContextOptions<SalesDbContext> options) : DbContext(options)
{
    public DbSet<Vente> Ventes => Set<Vente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vente = modelBuilder.Entity<Vente>();
        vente.ToTable("Ventes");
        vente.HasKey(v => v.Id);
        vente.Property(v => v.PrixUnitaire).HasPrecision(10, 2);
        vente.Property(v => v.Montant).HasPrecision(12, 2);
        vente.Property(v => v.DateVente)
            .HasConversion(date => date, date => DateTime.SpecifyKind(date, DateTimeKind.Utc));
        vente.HasIndex(v => v.DateVente);
    }
}
