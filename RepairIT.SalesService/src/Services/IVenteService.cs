using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public interface IVenteService
{
    Task<List<Vente>> ObtenirVentesAsync(DateTime? dateDebut = null, DateTime? dateFin = null, int? clientId = null);
    Task<Vente?> ObtenirVenteAsync(int id);
    Task<Vente> EnregistrerVenteAsync(VenteRequest requete);
}
