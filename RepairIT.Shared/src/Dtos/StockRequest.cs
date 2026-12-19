using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class StockRequest
{
    [Range(1, 1_000)]
    public int Quantite { get; set; }
}
