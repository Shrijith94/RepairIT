using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Services;

public interface IClientService
{
    Task<List<Client>> ObtenirClientsAsync();
    Task<Client?> ObtenirClientAsync(int id);
    Task<Client> CreerClientAsync(ClientRequest requete);
    Task<Client?> ModifierClientAsync(int id, ClientRequest requete);
    Task<string> ExporterClientsCsvAsync();
}