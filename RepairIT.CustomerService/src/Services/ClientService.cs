using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Services;

public class ClientService(CustomerDbContext context) : IClientService
{
    private const char SeparateurCsv = ';';

    public Task<List<Client>> ObtenirClientsAsync() =>
        context.Clients.AsNoTracking().OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();

    public Task<Client?> ObtenirClientAsync(int id) =>
        context.Clients.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Client> CreerClientAsync(ClientRequest requete)
    {
        var client = new Client {DateCreation = DateTime.UtcNow};
        AppliquerRequete(client, requete);

        context.Clients.Add(client);
        await context.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> ModifierClientAsync(int id, ClientRequest requete)
    {
        var client = await ObtenirClientAsync(id);
        if (client is null) return null;
        AppliquerRequete(client, requete);
        await context.SaveChangesAsync();
        return client;
    }
    private static void AppliquerRequete(Client client, ClientRequest requete)
    {
        client.Nom = requete.Nom;
        client.Prenom = requete.Prenom;
        client.Telephone = requete.Telephone;
        client.AdressePostale = requete.AdressePostale;
        client.Email = requete.Email;
    }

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

    private static string LigneCsv(params string[] valeurs) =>
        string.Join(SeparateurCsv, valeurs.Select(EchapperCsv));

    private static string EchapperCsv(string valeur)
    {
        if (valeur.IndexOfAny([SeparateurCsv, '"', '\n', '\r']) < 0)
        {
            return valeur;
        }
        return "\"" + valeur.Replace("\"", "\"\"") + "\"";
    }
}