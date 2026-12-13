namespace RepairIT.Shared.Dtos;

public class ChiffreAffaires
{
    public decimal Total { get; set; }
    public int NombreVentes { get; set; }
    public List<ChiffreAffairesMensuel> ParMois { get; set; } = [];
}

public class ChiffreAffairesMensuel
{
    public int Annee { get; set; }
    public int Mois { get; set; }
    public decimal Montant { get; set; }
    public int NombreVentes { get; set; }
}
