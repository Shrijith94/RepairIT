using RepairIT.Shared.Models;

namespace RepairIT.Shared.Dtos;

public class StatistiquesVentes
{
    public int NombreVentes { get; set; }
    public decimal ChiffreAffairesTotal { get; set; }
    public decimal ChiffreAffairesDuMois { get; set; }
    public decimal PanierMoyen { get; set; }
    public List<TopProduit> TopProduits { get; set; } = [];
    public List<Vente> DernieresVentes { get; set; } = [];
}
