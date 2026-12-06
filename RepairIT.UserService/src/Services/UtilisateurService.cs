using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;
using RepairIT.UserService.Data;

namespace RepairIT.UserService.Services;

public class UtilisateurService(UserDbContext context) : IUtilisateurService
{
    /*
     * Renvoie tous les utilisateurs, triés par nom
     * @return Task<List<Utilisateur>> : les utilisateurs
     */
    public Task<List<Utilisateur>> ObtenirUtilisateursAsync()
    {
        return context.Utilisateurs.OrderBy(u => u.Nom).ToListAsync();
    }

    /*
     * Renvoie un utilisateur
     * @param int id : l'identifiant de l'utilisateur
     * @return Task<Utilisateur?> : l'utilisateur, ou null s'il n'existe pas
     */
    public Task<Utilisateur?> ObtenirUtilisateurAsync(int id) =>
        context.Utilisateurs.Select(u => u).FirstOrDefaultAsync(u => u.Id == id);

    /*
     * Crée un utilisateur actif
     * @param CreerUtilisateurRequest requete : les infos de l'utilisateur
     * @return Task<Utilisateur> : l'utilisateur créé
     */
    public async Task<Utilisateur> CreerUtilisateurAsync(CreerUtilisateurRequest requete)
    {
        var utilisateur = new Utilisateur
        {
            Nom = requete.Nom,
            Prenom = requete.Prenom,
            Email = requete.Email,
            Role = requete.Role,
            EstActif = true,
            DateCreation = DateTime.UtcNow
        };

        context.Utilisateurs.Add(utilisateur);
        await context.SaveChangesAsync();
        return utilisateur;
    }
}
