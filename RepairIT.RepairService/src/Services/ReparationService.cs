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
            Description = requete.Description,
            Montant = requete.Montant,
            ClientId = requete.ClientId,
            UtilisateurId = requete.UtilisateurId,
            Statut = StatutReparation.EnCours,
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
     */
    public Task<Reparation?> CloturerReparationAsync(int id) =>
        ChangerStatutAsync(id, StatutReparation.EnCours, StatutReparation.Cloturee);

    /*
     * Archive une réparation cloturée
     * @param int id : l'identifiant de la réparation
     * @return Task<Reparation?> : la réparation archivée, ou null si elle n'existe pas
     */
    public Task<Reparation?> ArchiverReparationAsync(int id) =>
        ChangerStatutAsync(id, StatutReparation.Cloturee, StatutReparation.Archivee);

    /*
     * Passe une réparation d'un statut à l'autre
     * @param int id : l'identifiant de la réparation
     * @param StatutReparation attendu : le statut qu'elle doit avoir
     * @param StatutReparation nouveau : le statut à lui donner
     * @return Task<Reparation?> : la réparation modifiée, ou null si elle n'existe pas
     * @throws InvalidOperationException : si elle n'a pas le statut attendu
     */
    private async Task<Reparation?> ChangerStatutAsync(int id, StatutReparation attendu, StatutReparation nouveau)
    {
        var reparation = await ObtenirReparationAsync(id);
        if (reparation is null)
        {
            return null;
        }
        if (reparation.Statut != attendu)
        {
            throw new InvalidOperationException($"La réparation doit être {attendu}, elle est {reparation.Statut}");
        }
        reparation.Statut = nouveau;
        if (nouveau == StatutReparation.Cloturee)
        {
            reparation.DateCloture = DateTime.UtcNow;
        }
        await context.SaveChangesAsync();
        return reparation;
    }
}