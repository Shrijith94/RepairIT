using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class RetirerStockRequest
{
    [Range(1, 1_000)]
    public int Quantite { get; set; }
}
