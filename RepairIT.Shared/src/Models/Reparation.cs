using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

public class Reparation
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public StatutReparation Statut { get; set; }
    public DateTime DateDepot { get; set; }
    public DateTime? DateCloture { get; set; }
    public int ClientId { get; set; }
    public int UtilisateurId { get; set; }
}