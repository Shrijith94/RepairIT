using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.Shared.Configuration;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

public class SalesDbInitializer(
    SalesDbContext context,
    IOptions<DatabaseOptions> options,
    ILogger<SalesDbInitializer> logger)
{
    public async Task InitialiserAsync()
    {
        await context.Database.MigrateAsync();

        if (!options.Value.InsererDonneesInitiales || await context.Ventes.AnyAsync())
        {
            return;
        }
        context.Ventes.AddRange(
            CreerVente(joursAvant: 40, quantite: 1, prixUnitaire: 1299m, clientId: 1, ordinateurId: 1, utilisateurId: 2),
            CreerVente(joursAvant: 25, quantite: 2, prixUnitaire: 489m, clientId: 2, ordinateurId: 3, utilisateurId: 2),
            CreerVente(joursAvant: 12, quantite: 1, prixUnitaire: 949m, clientId: 3, ordinateurId: 2, utilisateurId: 1),
            CreerVente(joursAvant: 5, quantite: 1, prixUnitaire: 1590m, clientId: 1, ordinateurId: 4, utilisateurId: 1),
            CreerVente(joursAvant: 1, quantite: 3, prixUnitaire: 489m, clientId: 3, ordinateurId: 3, utilisateurId: 2));
        await context.SaveChangesAsync();
        logger.LogInformation("Base des ventes initialisée avec des ventes de démonstration");
    }

    /*
     * Construit une vente de démonstration
     * @param int joursAvant : il y a combien de jours la vente a eu lieu
     * @return Vente : la vente, avec son montant calculé
     */
    private static Vente CreerVente(int joursAvant, int quantite, decimal prixUnitaire, int clientId, int ordinateurId, int utilisateurId) =>
        new()
        {
            DateVente = DateTime.UtcNow.AddDays(-joursAvant),
            Quantite = quantite,
            PrixUnitaire = prixUnitaire,
            Montant = quantite * prixUnitaire,
            ClientId = clientId,
            OrdinateurId = ordinateurId,
            UtilisateurId = utilisateurId
        };
}
