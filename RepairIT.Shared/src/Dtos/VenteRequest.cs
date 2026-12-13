using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class VenteRequest
{
    [Range(1, 1_000)]
    public int Quantite { get; set; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal PrixUnitaire { get; set; }

    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue)]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue)]
    public int UtilisateurId { get; set; }
}
