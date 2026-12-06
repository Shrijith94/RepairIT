using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public class RepairDbInitializer(
    RepairDbContext context,
    IOptions<DatabaseOptions> options,
    ILogger<RepairDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        await context.Database.MigrateAsync();

        if (!options.Value.InsererDonneesInitiales || await context.Reparations.AnyAsync())
        {
            return;
        }
        context.Reparations.AddRange(
            new Reparation { Type = TypeReparation.ChangementEcran, Description = "Remplacement de l'écran", Montant = 120, Statut = StatutReparation.EnCours, DateDepot = DateTime.UtcNow, ClientId = 1, OrdinateurId = 2, UtilisateurId = 1 },
            new Reparation { Type = TypeReparation.ChangementBatterie, Description = "Changement de la batterie", Montant = 80, Statut = StatutReparation.Termine, DateDepot = DateTime.UtcNow.AddDays(-3), DateCloture = DateTime.UtcNow, ClientId = 2, OrdinateurId = 1, UtilisateurId = 2 });
        await context.SaveChangesAsync();
        logger.LogInformation("Base des réparations initialisée avec des réparations de démonstration");
    }
}