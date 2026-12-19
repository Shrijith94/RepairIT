using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Services;

public interface IStatistiquesVenteService
{
    Task<ChiffreAffaires> ObtenirChiffreAffairesAsync();
    Task<List<TopProduit>> ObtenirTopProduitsAsync(int nombre = 5);
    Task<StatistiquesVentes> ObtenirStatistiquesAsync();
    Task<string> ExporterChiffreAffairesCsvAsync();
    Task<string> ExporterTopProduitsCsvAsync(int nombre = 5);
}
