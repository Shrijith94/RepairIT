using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public class StatistiquesVenteService(SalesDbContext context) : IStatistiquesVenteService
{
    private const char SeparateurCsv = ';';
    private const int NombreProduitsTableauDeBord = 5;
    private const int NombreDernieresVentes = 5;

    /*
     * Renvoie le chiffre d'affaires total et son détail mensuel
     * @return Task<ChiffreAffaires> : le chiffre d'affaires
     */
    public async Task<ChiffreAffaires> ObtenirChiffreAffairesAsync()
    {
        var total = await context.Ventes.SumAsync(v => (decimal?)v.Montant) ?? 0m;
        var nombreVentes = await context.Ventes.CountAsync();
        var parMois = await context.Ventes
            .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
            .Select(g => new ChiffreAffairesMensuel
            {
                Annee = g.Key.Year,
                Mois = g.Key.Month,
                Montant = g.Sum(v => v.Montant),
                NombreVentes = g.Count()
            })
            .OrderBy(c => c.Annee)
            .ThenBy(c => c.Mois)
            .ToListAsync();

        return new ChiffreAffaires
        {
            Total = total,
            NombreVentes = nombreVentes,
            ParMois = parMois
        };
    }

    /*
     * Renvoie les produits les plus vendus, classés par quantité
     * @param int nombre : le nombre de produits à renvoyer
     * @return Task<List<TopProduit>> : les produits classés
     * @throws ArgumentOutOfRangeException : si le nombre demandé est inférieur à 1
     */
    public Task<List<TopProduit>> ObtenirTopProduitsAsync(int nombre = 5)
    {
        if (nombre < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(nombre), "Le nombre de produits doit être supérieur à zéro");
        }

        return TopProduits(context.Ventes, nombre);
    }

    /*
     * Renvoie les statistiques générales du tableau de bord
     * @return Task<StatistiquesVentes> : les statistiques
     */
    public async Task<StatistiquesVentes> ObtenirStatistiquesAsync()
    {
        var ventes = context.Ventes;
        var maintenant = DateTime.UtcNow;
        var debutDuMois = DateTime.SpecifyKind(new DateTime(maintenant.Year, maintenant.Month, 1), DateTimeKind.Utc);
        var debutDuMoisSuivant = debutDuMois.AddMonths(1);
        var nombreVentes = await ventes.CountAsync();
        var chiffreAffairesTotal = await ventes.SumAsync(v => (decimal?)v.Montant) ?? 0m;
        var ventesDuMois = ventes.Where(v => v.DateVente >= debutDuMois && v.DateVente < debutDuMoisSuivant);
        var chiffreAffairesDuMois = await ventesDuMois.SumAsync(v => (decimal?)v.Montant) ?? 0m;
        var panierMoyen = nombreVentes == 0
            ? 0m
            : await ventes.AverageAsync(v => v.Montant);
        var topProduits = await TopProduits(ventes, NombreProduitsTableauDeBord);
        var dernieresVentes = await ventes
            .OrderByDescending(v => v.DateVente)
            .Take(NombreDernieresVentes)
            .ToListAsync();

        return new StatistiquesVentes
        {
            NombreVentes = nombreVentes,
            ChiffreAffairesTotal = chiffreAffairesTotal,
            ChiffreAffairesDuMois = chiffreAffairesDuMois,
            PanierMoyen = panierMoyen,
            TopProduits = topProduits,
            DernieresVentes = dernieresVentes
        };
    }

    /*
     * Exporte le chiffre d'affaires mensuel et son total en CSV
     * @return Task<string> : le contenu du fichier
     */
    public async Task<string> ExporterChiffreAffairesCsvAsync()
    {
        var chiffreAffaires = await ObtenirChiffreAffairesAsync();
        var csv = new StringBuilder();
        csv.AppendLine(LigneCsv("Periode", "Annee", "Mois", "Montant", "NombreVentes"));
        csv.AppendLine(LigneCsv(
            "Total",
            string.Empty,
            string.Empty,
            chiffreAffaires.Total.ToString(CultureInfo.InvariantCulture),
            chiffreAffaires.NombreVentes.ToString(CultureInfo.InvariantCulture)));
        foreach (var mois in chiffreAffaires.ParMois)
        {
            csv.AppendLine(LigneCsv(
                "Mois",
                mois.Annee.ToString(CultureInfo.InvariantCulture),
                mois.Mois.ToString(CultureInfo.InvariantCulture),
                mois.Montant.ToString(CultureInfo.InvariantCulture),
                mois.NombreVentes.ToString(CultureInfo.InvariantCulture)));
        }
        return csv.ToString();
    }

    /*
     * Exporte le classement des produits vendus en CSV
     * @param int nombre : le nombre de produits à exporter
     * @return Task<string> : le contenu du fichier
     */
    public async Task<string> ExporterTopProduitsCsvAsync(int nombre = 5)
    {
        var produits = await ObtenirTopProduitsAsync(nombre);
        var csv = new StringBuilder();
        csv.AppendLine(LigneCsv("OrdinateurId", "QuantiteVendue", "MontantTotal"));
        foreach (var produit in produits)
        {
            csv.AppendLine(LigneCsv(
                produit.OrdinateurId.ToString(CultureInfo.InvariantCulture),
                produit.QuantiteVendue.ToString(CultureInfo.InvariantCulture),
                produit.MontantTotal.ToString(CultureInfo.InvariantCulture)));
        }
        return csv.ToString();
    }

    private static Task<List<TopProduit>> TopProduits(IQueryable<Vente> ventes, int nombre) =>
        ventes
            .GroupBy(v => v.OrdinateurId)
            .Select(g => new TopProduit
            {
                OrdinateurId = g.Key,
                QuantiteVendue = g.Sum(v => v.Quantite),
                MontantTotal = g.Sum(v => v.Montant)
            })
            .OrderByDescending(p => p.QuantiteVendue)
            .ThenBy(p => p.OrdinateurId)
            .Take(nombre)
            .ToListAsync();

    private static string LigneCsv(params string[] valeurs) =>
        string.Join(SeparateurCsv, valeurs.Select(EchapperCsv));

    private static string EchapperCsv(string valeur)
    {
        if (valeur.IndexOfAny([SeparateurCsv, '"', '\n', '\r']) < 0)
        {
            return valeur;
        }
        return "\"" + valeur.Replace("\"", "\"\"") + "\"";
    }
}
