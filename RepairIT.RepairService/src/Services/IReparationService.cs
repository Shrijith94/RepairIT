using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

public interface IReparationService
{
    Task<List<Reparation>> ObtenirReparationsAsync();
    Task<Reparation?> ObtenirReparationAsync(int id);
    Task<Reparation> EnregistrerReparationAsync(ReparationRequest requete);
    Task<Reparation?> CloturerReparationAsync(int id);
    Task<Reparation?> ArchiverReparationAsync(int id);
}