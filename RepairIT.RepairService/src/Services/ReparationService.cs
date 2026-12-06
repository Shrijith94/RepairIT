using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

public class ReparationService(RepairDbContext context) : IReparationService
{
    /*
     * Renvoie toutes les réparations, les plus récentes en premier
     * @return Task<List<Reparation>> : les réparations
     */
    public Task<List<Reparation>> ObtenirReparationsAsync() =>
        context.Reparations.OrderByDescending(r => r.DateDepot).ToListAsync();

    /*
     * Renvoie une réparation
     * @param int id : l'identifiant de la réparation
     * @return Task<Reparation?> : la réparation, ou null si elle n'existe pas
     */
    public Task<Reparation?> ObtenirReparationAsync(int id) =>
        context.Reparations.FirstOrDefaultAsync(r => r.Id == id);

    /*
     * enregistre une nouvelle réparation
     * @param ReparationRequest requete : les infos de la réparation
     * @return Task<Reparation> : la réparation enregistrée
     */
    public async Task<Reparation> EnregistrerReparationAsync(ReparationRequest requete)
    {
        var reparation = new Reparation
        {
            Type = requete.Type,
            Description = requete.Description,
            Montant = requete.Montant,
            ClientId = requete.ClientId,
            OrdinateurId = requete.OrdinateurId,
            UtilisateurId = requete.UtilisateurId,
            Statut = StatutReparation.EnAttente,
            DateDepot = DateTime.UtcNow
        };
        context.Reparations.Add(reparation);
        await context.SaveChangesAsync();
        return reparation;
    }

    /*
     * Cloture une réparation en cours
     * @param int id : l'identifiant de la réparation
     * @return Task<Reparation?> : la réparation clôturée, ou null si elle n'existe pas
     * @throws InvalidOperationException : si elle est archivée ou déjà terminée, livrée ou annulée
     */
    public async Task<Reparation?> CloturerReparationAsync(int id)
    {
        var reparation = await ObtenirReparationAsync(id);
        if (reparation is null)
        {
            return null;
        }
        if (reparation.EstArchivee || EstFinie(reparation))
        {
            throw new InvalidOperationException($"Impossible de clôturer une réparation {reparation.Statut}");
        }
        reparation.Statut = StatutReparation.Termine;
        reparation.DateCloture = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return reparation;
    }

    /*
     * Archive une réparation terminée, livrée ou annulée
     * @param int id : l'identifiant de la réparation
     * @return Task<Reparation?> : la réparation archivée, ou null si elle n'existe pas
     * @throws InvalidOperationException : si elle n'est pas finie ou déjà archivée
     */
    public async Task<Reparation?> ArchiverReparationAsync(int id)
    {
        var reparation = await ObtenirReparationAsync(id);
        if (reparation is null)
        {
            return null;
        }
        if (reparation.EstArchivee || !EstFinie(reparation))
        {
            throw new InvalidOperationException($"Impossible d'archiver une réparation {reparation.Statut}");
        }
        reparation.EstArchivee = true;
        await context.SaveChangesAsync();
        return reparation;
    }

    /*
     * Indique si une réparation est finie
     * @param Reparation reparation : la réparation
     * @return bool : true si elle est terminée, livrée ou annulée
     */
    private static bool EstFinie(Reparation reparation) =>
        reparation.Statut is StatutReparation.Termine or StatutReparation.Livre or StatutReparation.Annule;
}