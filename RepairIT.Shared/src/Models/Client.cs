namespace RepairIT.Shared.Models;

public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string AdressePostale { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime DateCreation { get; set; }
}
