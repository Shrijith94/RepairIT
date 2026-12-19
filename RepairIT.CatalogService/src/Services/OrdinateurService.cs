using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Services;

public class OrdinateurService(CatalogDbContext context) : IOrdinateurService
{
    /*
     * Renvoie tous les ordinateurs
     * @return Task<List<Ordinateur>> : les ordinateurs
     */
    public Task<List<Ordinateur>> ObtenirOrdinateursAsync(){
        return context.Ordinateurs.Select(o => o).ToListAsync();
    }

    /*
     * Renvoie un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @return Task<Ordinateur?> : l'ordinateur, ou null s'il n'existe pas
     */
    public Task<Ordinateur?> ObtenirOrdinateurAsync(int id) =>
        context.Ordinateurs.FirstOrDefaultAsync(o => o.Id == id);

    /*
     * Ajoute un ordinateur au catalogue
     * @param OrdinateurRequest requete : les infos de l'ordinateur
     * @return Task<Ordinateur> : l'ordinateur créé
     */
    public async Task<Ordinateur> CreerOrdinateurAsync(OrdinateurRequest requete)
    {
        var ordinateur = new Ordinateur { DateAjout = DateTime.UtcNow };
        AppliquerRequete(ordinateur, requete);

        context.Ordinateurs.Add(ordinateur);
        await context.SaveChangesAsync();
        return ordinateur;
    }

    /*
     * Modifie un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @param OrdinateurRequest requete : les nouvelles infos
     * @return Task<Ordinateur?> : l'ordinateur modifié, ou null s'il n'existe pas
     */
    public async Task<Ordinateur?> ModifierOrdinateurAsync(int id, OrdinateurRequest requete)
    {
        var ordinateur = await ObtenirOrdinateurAsync(id);
        if (ordinateur is null)
        {
            return null;
        }
        AppliquerRequete(ordinateur, requete);
        await context.SaveChangesAsync();
        return ordinateur;
    }

    /*
     * Supprime un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @return Task<bool> : true si supprimé, false s'il n'existe pas
     */
    public async Task<bool> SupprimerOrdinateurAsync(int id)
    {
        var ordinateur = await ObtenirOrdinateurAsync(id);
        if (ordinateur != null)
        {
            context.Ordinateurs.Remove(ordinateur);
            await context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    /*
     * Retire une quantité du stock d'un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @param int quantite : la quantité à retirer
     * @return Task<Ordinateur?> : l'ordinateur avec son nouveau stock, ou null s'il n'existe pas
     * @throws StockInsuffisantException : si le stock est inférieur à la quantité demandée
     */
    public async Task<Ordinateur?> RetirerStockAsync(int id, int quantite)
    {
        var ordinateur = await ObtenirOrdinateurAsync(id);
        if (ordinateur is null)
        {
            return null;
        }
        if (ordinateur.QuantiteEnStock < quantite)
        {
            throw new StockInsuffisantException(id, quantite, ordinateur.QuantiteEnStock);
        }
        ordinateur.QuantiteEnStock -= quantite;
        await context.SaveChangesAsync();
        return ordinateur;
    }

    /*
     * Ajoute une quantité au stock d'un ordinateur (réapprovisionnement ou annulation d'un retrait)
     * @param int id : l'identifiant de l'ordinateur
     * @param int quantite : la quantité à ajouter
     * @return Task<Ordinateur?> : l'ordinateur avec son nouveau stock, ou null s'il n'existe pas
     */
    public async Task<Ordinateur?> AjouterStockAsync(int id, int quantite)
    {
        var ordinateur = await ObtenirOrdinateurAsync(id);
        if (ordinateur is null)
        {
            return null;
        }
        ordinateur.QuantiteEnStock += quantite;
        await context.SaveChangesAsync();
        return ordinateur;
    }

    /*
     * Recopie les champs de la requête dans l'ordinateur
     * @param Ordinateur ordinateur : l'ordinateur à remplir
     * @param OrdinateurRequest requete : les infos reçues
     */
    private static void AppliquerRequete(Ordinateur ordinateur, OrdinateurRequest requete)
    {
        ordinateur.Nom = requete.Nom;
        ordinateur.Marque = requete.Marque;
        ordinateur.Processeur = requete.Processeur;
        ordinateur.RamGo = requete.RamGo;
        ordinateur.StockageGo = requete.StockageGo;
        ordinateur.Type = requete.Type;
        ordinateur.Etat = requete.Etat;
        ordinateur.Prix = requete.Prix;
        ordinateur.QuantiteEnStock = requete.QuantiteEnStock;
    }
}
