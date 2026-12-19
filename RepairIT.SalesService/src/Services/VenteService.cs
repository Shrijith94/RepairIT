using System.Net;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Extensions;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public class VenteService(
    SalesDbContext context,
    IHttpClientFactory httpClientFactory,
    ILogger<VenteService> logger) : IVenteService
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
     * Enregistre une nouvelle vente après avoir vérifié que le client, l'ordinateur et l'utilisateur existent
     * et que le stock suffit. Le prix unitaire est celui du catalogue et la quantité vendue est retirée du stock.
     * Si l'enregistrement de la vente échoue après le retrait, la quantité est remise dans le stock
     * @param VenteRequest requete : les infos de la vente
     * @return Task<Vente> : la vente enregistrée
     * @throws ClientNonTrouveException : si le client n'existe pas
     * @throws OrdinateurNonTrouveException : si l'ordinateur n'existe pas
     * @throws UtilisateurNonTrouveException : si l'utilisateur n'existe pas
     * @throws StockInsuffisantException : si le stock est inférieur à la quantité demandée
     * @throws HttpRequestException : si un service distant est indisponible
     */
    public async Task<Vente> EnregistrerVenteAsync(VenteRequest requete)
    {
        var client = httpClientFactory.CreateClient("CustomerService").ExisteAsync($"api/clients/{requete.ClientId}");
        var ordinateur = httpClientFactory.CreateClient("CatalogService").ObtenirAsync<Ordinateur>($"api/ordinateurs/{requete.OrdinateurId}");
        var utilisateur = httpClientFactory.CreateClient("UserService").ExisteAsync($"api/utilisateurs/{requete.UtilisateurId}");
        await Task.WhenAll(client, ordinateur, utilisateur);

        if (!client.Result)
        {
            throw new ClientNonTrouveException(requete.ClientId);
        }
        if (ordinateur.Result is null)
        {
            throw new OrdinateurNonTrouveException(requete.OrdinateurId);
        }
        if (!utilisateur.Result)
        {
            throw new UtilisateurNonTrouveException(requete.UtilisateurId);
        }
        await RetirerStockAsync(ordinateur.Result, requete.Quantite);

        var vente = CreerVente(requete, ordinateur.Result.Prix);
        try
        {
            context.Ventes.Add(vente);
            await context.SaveChangesAsync();
        }
        catch
        {
            await RemettreStockAsync(requete.OrdinateurId, requete.Quantite);
            throw;
        }
        return vente;
    }

    /*
     * Construit une vente à partir de la requête et du prix du catalogue
     * @param VenteRequest requete : les infos de la vente
     * @param decimal prixUnitaire : le prix de l'ordinateur dans le catalogue
     * @return Vente : la vente, avec son montant calculé
     */
    private static Vente CreerVente(VenteRequest requete, decimal prixUnitaire) => new()
    {
        Quantite = requete.Quantite,
        PrixUnitaire = prixUnitaire,
        Montant = requete.Quantite * prixUnitaire,
        ClientId = requete.ClientId,
        OrdinateurId = requete.OrdinateurId,
        UtilisateurId = requete.UtilisateurId,
        DateVente = DateTime.UtcNow
    };

    /*
     * Vérifie le stock d'un ordinateur puis demande au CatalogService d'en retirer la quantité vendue
     * @param Ordinateur ordinateur : l'ordinateur vendu, tel que renvoyé par le CatalogService
     * @param int quantite : la quantité vendue
     * @throws StockInsuffisantException : si le stock est inférieur à la quantité
     * @throws HttpRequestException : si le CatalogService est indisponible ou renvoie une autre erreur
     */
    private async Task RetirerStockAsync(Ordinateur ordinateur, int quantite)
    {
        if (ordinateur.QuantiteEnStock < quantite)
        {
            throw new StockInsuffisantException(ordinateur.Id, quantite, ordinateur.QuantiteEnStock);
        }
        var reponse = await httpClientFactory.CreateClient("CatalogService")
            .PutAsJsonAsync($"api/ordinateurs/{ordinateur.Id}/stock/retirer", new StockRequest { Quantite = quantite });
        if (reponse.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new StockInsuffisantException(ordinateur.Id, quantite, ordinateur.QuantiteEnStock);
        }
        reponse.EnsureSuccessStatusCode();
    }

    /*
     * Remet dans le stock une quantité retirée pour une vente qui n'a pas pu être enregistrée.
     * Si le CatalogService ne répond pas, l'erreur est journalisée pour corriger le stock à la main
     * @param int ordinateurId : l'identifiant de l'ordinateur
     * @param int quantite : la quantité à remettre
     */
    private async Task RemettreStockAsync(int ordinateurId, int quantite)
    {
        try
        {
            var reponse = await httpClientFactory.CreateClient("CatalogService")
                .PutAsJsonAsync($"api/ordinateurs/{ordinateurId}/stock/ajouter", new StockRequest { Quantite = quantite });
            reponse.EnsureSuccessStatusCode();
            logger.LogWarning("Vente non enregistrée : {Quantite} remis en stock pour l'ordinateur {Id}", quantite, ordinateurId);
        }
        catch (HttpRequestException e)
        {
            logger.LogError(e, "Vente non enregistrée et stock non remis : ajouter {Quantite} à l'ordinateur {Id} à la main",
                quantite, ordinateurId);
        }
    }

    /*
     * Ramène une date à minuit, en UTC (PostgreSQL refuse les dates sans fuseau)
     * @param DateTime date : la date reçue
     * @return DateTime : le début du jour en UTC
     */
    private static DateTime DebutDuJourUtc(DateTime date) =>
        DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
}
