using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Services;

public class ClientService(CustomerDbContext context) : IClientService
{
    private const char SeparateurCsv = ';';

    /*
     * Renvoie tous les clients, triés par nom puis prénom
     * @return Task<List<Client>> : les clients
     */
    public Task<List<Client>> ObtenirClientsAsync() =>
        context.Clients.OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();

    /*
     * Renvoie un client
     * @param int id : l'identifiant du client
     * @return Task<Client?> : le client, ou null s'il n'existe pas
     */
    public Task<Client?> ObtenirClientAsync(int id) =>
        context.Clients.FirstOrDefaultAsync(c => c.Id == id);

    /*
     * Crée un client
     * @param ClientRequest requete : les infos du client
     * @return Task<Client> : le client créé
     */
    public async Task<Client> CreerClientAsync(ClientRequest requete)
    {
        var client = new Client {DateCreation = DateTime.UtcNow};
        AppliquerRequete(client, requete);

        context.Clients.Add(client);
        await context.SaveChangesAsync();
        return client;
    }

    /*
     * Modifie un client
     * @param int id : l'identifiant du client
     * @param ClientRequest requete : les nouvelles infos
     * @return Task<Client?> : le client modifié, ou null s'il n'existe pas
     */
    public async Task<Client?> ModifierClientAsync(int id, ClientRequest requete)
    {
        var client = await ObtenirClientAsync(id);
        if (client is null) return null;
        AppliquerRequete(client, requete);
        await context.SaveChangesAsync();
        return client;
    }

    /*
     * Recopie les champs de la requête dans le client
     * @param Client client : le client à remplir
     * @param ClientRequest requete : les infos reçues
     */
    private static void AppliquerRequete(Client client, ClientRequest requete)
    {
        client.Nom = requete.Nom;
        client.Prenom = requete.Prenom;
        client.Telephone = requete.Telephone;
        client.AdressePostale = requete.AdressePostale;
        client.Email = requete.Email;
    }

    /*
     * Exporte tous les clients en CSV
     * @return Task<string> : le contenu du fichier
     */
    public async Task<string> ExporterClientsCsvAsync()
    {
        var clients = await ObtenirClientsAsync();
        var csv = new StringBuilder();
        csv.AppendLine(LigneCsv("Id", "Nom", "Prenom", "Telephone", "AdressePostale", "Email", "DateCreation"));
        foreach (var client in clients)
        {
            csv.AppendLine(LigneCsv(
                client.Id.ToString(),
                client.Nom,
                client.Prenom,
                client.Telephone,
                client.AdressePostale,
                client.Email ?? string.Empty,
                client.DateCreation.ToString("yyyy-MM-dd")));
        }
        return csv.ToString();
    }

    /*
     * Construit une ligne du CSV
     * @param string[] valeurs : les valeurs de la ligne
     * @return string : la ligne
     */
    private static string LigneCsv(params string[] valeurs) =>
        string.Join(SeparateurCsv, valeurs.Select(EchapperCsv));

    /*
     * Met la valeur entre guillemets si elle contient un « ; », un guillemet ou un retour à la ligne
     * @param string valeur : la valeur à écrire
     * @return string : la valeur prête pour le CSV
     */
    private static string EchapperCsv(string valeur)
    {
        if (valeur.IndexOfAny([SeparateurCsv, '"', '\n', '\r']) < 0)
        {
            return valeur;
        }
        return "\"" + valeur.Replace("\"", "\"\"") + "\"";
    }
}