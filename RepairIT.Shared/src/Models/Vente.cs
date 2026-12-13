namespace RepairIT.Shared.Models;

public class Vente
{
    public int Id { get; set; }
    public DateTime DateVente { get; set; }
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
    public decimal Montant { get; set; }
    public int ClientId { get; set; }
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }
}
