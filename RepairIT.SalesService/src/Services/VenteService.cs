using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public class VenteService(SalesDbContext context) : IVenteService
{
    /*
     * Renvoie l'historique des ventes, les plus récentes en premier
     * @param DateTime? dateDebut : premier jour inclus (facultatif)
     * @param DateTime? dateFin : dernier jour inclus (facultatif)
     * @param int? clientId : ne garder que les ventes de ce client (facultatif)
     * @return Task<List<Vente>> : les ventes
     * @throws ArgumentException : si la date de début est après la date de fin
     */
    public Task<List<Vente>> ObtenirVentesAsync(DateTime? dateDebut = null, DateTime? dateFin = null, int? clientId = null)
    {
        if (dateDebut > dateFin)
        {
            throw new ArgumentException("La date de début doit être avant la date de fin");
        }
        return Filtrer(context.Ventes, dateDebut, dateFin, clientId)
            .OrderByDescending(v => v.DateVente)
            .ToListAsync();
    }

    /*
     * Applique les filtres facultatifs de l'historique
     * @param IQueryable<Vente> ventes : les ventes à filtrer
     * @param DateTime? dateDebut : premier jour inclus
     * @param DateTime? dateFin : dernier jour inclus
     * @param int? clientId : identifiant du client
     * @return IQueryable<Vente> : la requête filtrée
     */
    private static IQueryable<Vente> Filtrer(IQueryable<Vente> ventes, DateTime? dateDebut, DateTime? dateFin, int? clientId)
    {
        if (dateDebut.HasValue)
        {
            var debut = DebutDuJourUtc(dateDebut.Value);
            ventes = ventes.Where(v => v.DateVente >= debut);
        }
        if (dateFin.HasValue)
        {
            var lendemain = DebutDuJourUtc(dateFin.Value).AddDays(1);
            ventes = ventes.Where(v => v.DateVente < lendemain);
        }
        if (clientId.HasValue)
        {
            ventes = ventes.Where(v => v.ClientId == clientId.Value);
        }
        return ventes;
    }

    /*
     * Renvoie une vente
     * @param int id : l'identifiant de la vente
     * @return Task<Vente?> : la vente, ou null si elle n'existe pas
     */
    public Task<Vente?> ObtenirVenteAsync(int id) =>
        context.Ventes.FirstOrDefaultAsync(v => v.Id == id);

    /*
     * Enregistre une nouvelle vente, le montant est calculé à partir de la quantité et du prix unitaire
     * @param VenteRequest requete : les infos de la vente
     * @return Task<Vente> : la vente enregistrée
     */
    public async Task<Vente> EnregistrerVenteAsync(VenteRequest requete)
    {
        var vente = new Vente
        {
            Quantite = requete.Quantite,
            PrixUnitaire = requete.PrixUnitaire,
            Montant = requete.Quantite * requete.PrixUnitaire,
            ClientId = requete.ClientId,
            OrdinateurId = requete.OrdinateurId,
            UtilisateurId = requete.UtilisateurId,
            DateVente = DateTime.UtcNow
        };
        context.Ventes.Add(vente);
        await context.SaveChangesAsync();
        return vente;
    }

    /*
     * Ramène une date à minuit, en UTC (PostgreSQL refuse les dates sans fuseau)
     * @param DateTime date : la date reçue
     * @return DateTime : le début du jour en UTC
     */
    private static DateTime DebutDuJourUtc(DateTime date) =>
        DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
}
