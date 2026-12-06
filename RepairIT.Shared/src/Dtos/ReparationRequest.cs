using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class ReparationRequest
{
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal Montant { get; set; }

    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue)]
    public int UtilisateurId { get; set; }
}