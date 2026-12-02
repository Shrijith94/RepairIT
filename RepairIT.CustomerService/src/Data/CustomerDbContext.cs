using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

public class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var client = modelBuilder.Entity<Client>();
        client.ToTable("Clients");
        client.HasKey(c => c.Id);
        client.Property(c => c.Nom).IsRequired().HasMaxLength(100);
        client.Property(c => c.Prenom).IsRequired().HasMaxLength(100);
        client.Property(c => c.Telephone).IsRequired().HasMaxLength(20);
        client.Property(c => c.AdressePostale).IsRequired().HasMaxLength(250);
        client.Property(c => c.Email).HasMaxLength(150);
        client.Property(c => c.DateCreation)
            .HasConversion(date => date, date => DateTime.SpecifyKind(date, DateTimeKind.Utc));
        client.HasIndex(c => c.Nom);
    }
}