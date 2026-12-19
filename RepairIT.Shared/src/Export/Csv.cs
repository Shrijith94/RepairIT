namespace RepairIT.Shared.Export;

/*
 * Construction des lignes des exports CSV, partagée par tous les services.
 * Le séparateur est « ; » pour que le fichier s'ouvre directement en colonnes dans Excel en français
 */
public static class Csv
{
    public const char Separateur = ';';

    /*
     * Construit une ligne du CSV
     * @param string[] valeurs : les valeurs de la ligne
     * @return string : la ligne, avec les valeurs séparées par « ; »
     */
    public static string Ligne(params string[] valeurs) =>
        string.Join(Separateur, valeurs.Select(Echapper));

    /*
     * Met la valeur entre guillemets si elle contient un « ; », un guillemet ou un retour à la ligne
     * @param string valeur : la valeur à écrire
     * @return string : la valeur prête pour le CSV
     */
    private static string Echapper(string valeur)
    {
        if (valeur.IndexOfAny([Separateur, '"', '\n', '\r']) < 0)
        {
            return valeur;
        }
        return "\"" + valeur.Replace("\"", "\"\"") + "\"";
    }
}
