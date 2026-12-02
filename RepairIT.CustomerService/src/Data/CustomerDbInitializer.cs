using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

public class CustomerDbInitializer(
    CustomerDbContext context,
    IOptions<DatabaseOptions> options,
    ILogger<CustomerDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        if (options.Value.RecreerAuDemarrage)
        {
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.MigrateAsync();

        if (!options.Value.InsererDonneesInitiales || await context.Clients.AnyAsync())
        {
            return;
        }
        context.Clients.AddRange(
            new Client { Nom = "Santhakumar", Prenom = "Shrijith", Telephone = "0612126342", AdressePostale = "14 rue de la Guerre, 75018 Paris", Email = "ss@example.com", DateCreation = DateTime.UtcNow },
            new Client { Nom = "Molawka", Prenom = "Leonardo", Telephone = "0796325418", AdressePostale = "39 avenue du Retour, 94800 Villejuif", DateCreation = DateTime.UtcNow },
            new Client { Nom = "Yu", Prenom = "Davis", Telephone = "0745128963", AdressePostale = "45 boulevard de la Fin, 75001 Paris", Email = "da.yu@example.com", DateCreation = DateTime.UtcNow });
        await context.SaveChangesAsync();
        logger.LogInformation("Base des clients initialisée avec des clients de démonstration");
    }
}