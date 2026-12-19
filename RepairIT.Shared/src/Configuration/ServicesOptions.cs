namespace RepairIT.Shared.Configuration;

public class ServicesOptions
{
    public const string Section = "Services";

    public string UserService { get; set; } = string.Empty;

    public string CustomerService { get; set; } = string.Empty;

    public string CatalogService { get; set; } = string.Empty;
}
