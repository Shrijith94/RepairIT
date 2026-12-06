using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class ClientRequest
{
    [Required, StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string AdressePostale { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }
}