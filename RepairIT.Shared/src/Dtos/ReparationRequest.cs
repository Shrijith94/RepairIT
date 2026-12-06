using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

public class ReparationRequest
{
    [EnumDataType(typeof(TypeReparation))]
    public TypeReparation Type { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal Montant { get; set; }

    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue)]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue)]
    public int UtilisateurId { get; set; }
}