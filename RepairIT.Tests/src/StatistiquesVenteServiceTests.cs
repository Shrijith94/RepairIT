using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Models;

namespace RepairIT.Tests;

public class StatistiquesVenteServiceTests
{
    private readonly SalesDbContext _context = new(
        new DbContextOptionsBuilder<SalesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private readonly StatistiquesVenteService _service;

    public StatistiquesVenteServiceTests()
    {
        _service = new StatistiquesVenteService(_context);
    }

    [Fact]
    public async Task ObtenirChiffreAffairesTotalEtParMois()
    {
        await AjouterVentesAsync(
            NouvelleVente(new DateTime(2026, 12, 2), 1, 2, 100m),
            NouvelleVente(new DateTime(2026, 12, 12), 1, 1, 50m),
            NouvelleVente(new DateTime(2027, 1, 3), 2, 1, 200m));

        var chiffreAffaires = await _service.ObtenirChiffreAffairesAsync();

        chiffreAffaires.Total.Should().Be(450m);
        chiffreAffaires.NombreVentes.Should().Be(3);
        chiffreAffaires.ParMois.Should().HaveCount(2);
        chiffreAffaires.ParMois[0].Should().BeEquivalentTo(new
        {
            Annee = 2026,
            Mois = 12,
            Montant = 250m,
            NombreVentes = 2
        });
        chiffreAffaires.ParMois[1].Should().BeEquivalentTo(new
        {
            Annee = 2027,
            Mois = 1,
            Montant = 200m,
            NombreVentes = 1
        });
    }

    [Fact]
    public async Task ObtenirLesProduitsLesPlusVendusEnAgregeantLesVentes()
    {
        await AjouterVentesAsync(
            NouvelleVente(new DateTime(2026, 12, 1), 2, 2, 100m),
            NouvelleVente(new DateTime(2026, 12, 2), 1, 1, 250m),
            NouvelleVente(new DateTime(2026, 12, 3), 2, 3, 80m));

        var produits = await _service.ObtenirTopProduitsAsync(1);

        produits.Should().ContainSingle();
        produits[0].OrdinateurId.Should().Be(2);
        produits[0].QuantiteVendue.Should().Be(5);
        produits[0].MontantTotal.Should().Be(440m);
    }

    [Fact]
    public async Task RefuserUnNombreDeProduitsInferieurAUn()
    {
        var obtenir = () => _service.ObtenirTopProduitsAsync(0);

        await obtenir.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task TableauDeBordSansVenteRenvoieUneMoyenneNulle()
    {
        var statistiques = await _service.ObtenirStatistiquesAsync();

        statistiques.NombreVentes.Should().Be(0);
        statistiques.ChiffreAffairesTotal.Should().Be(0m);
        statistiques.ChiffreAffairesDuMois.Should().Be(0m);
        statistiques.PanierMoyen.Should().Be(0m);
        statistiques.TopProduits.Should().BeEmpty();
        statistiques.DernieresVentes.Should().BeEmpty();
    }

    [Fact]
    public async Task TableauDeBordCalculeLesIndicateursEtLimiteLesVentesRecentes()
    {
        var maintenant = DateTime.UtcNow;
        var debutDuMois = new DateTime(maintenant.Year, maintenant.Month, 1);
        await AjouterVentesAsync(
            NouvelleVente(debutDuMois.AddDays(-1), 1, 1, 100m),
            NouvelleVente(debutDuMois, 2, 2, 50m),
            NouvelleVente(debutDuMois.AddDays(1), 2, 1, 100m),
            NouvelleVente(debutDuMois.AddDays(2), 3, 1, 200m),
            NouvelleVente(debutDuMois.AddDays(3), 4, 1, 300m),
            NouvelleVente(debutDuMois.AddDays(4), 5, 1, 400m),
            NouvelleVente(debutDuMois.AddDays(5), 6, 1, 500m));

        var statistiques = await _service.ObtenirStatistiquesAsync();

        statistiques.NombreVentes.Should().Be(7);
        statistiques.ChiffreAffairesTotal.Should().Be(1700m);
        statistiques.ChiffreAffairesDuMois.Should().Be(1600m);
        statistiques.PanierMoyen.Should().Be(1700m / 7);
        statistiques.TopProduits.Should().HaveCount(5);
        statistiques.TopProduits[0].OrdinateurId.Should().Be(2);
        statistiques.DernieresVentes.Should().HaveCount(5).And.BeInDescendingOrder(v => v.DateVente);
    }

    [Fact]
    public async Task ExporterLeChiffreAffairesEtLesProduitsEnCsvAvecSeparateurSemicolon()
    {
        await AjouterVentesAsync(NouvelleVente(new DateTime(2026, 12, 1), 3, 2, 45.50m));

        var chiffreAffairesCsv = await _service.ExporterChiffreAffairesCsvAsync();
        var produitsCsv = await _service.ExporterTopProduitsCsvAsync();

        chiffreAffairesCsv.Should().Contain("Periode;Annee;Mois;Montant;NombreVentes");
        chiffreAffairesCsv.Should().Contain("Total;;;91.00;1");
        chiffreAffairesCsv.Should().Contain("Mois;2026;12;91.00;1");
        produitsCsv.Should().Contain("OrdinateurId;QuantiteVendue;MontantTotal");
        produitsCsv.Should().Contain("3;2;91");
    }

    private async Task AjouterVentesAsync(params Vente[] ventes)
    {
        _context.Ventes.AddRange(ventes);
        await _context.SaveChangesAsync();
    }

    private static Vente NouvelleVente(DateTime date, int ordinateurId, int quantite, decimal prixUnitaire) => new()
    {
        DateVente = DateTime.SpecifyKind(date, DateTimeKind.Utc),
        Quantite = quantite,
        PrixUnitaire = prixUnitaire,
        Montant = quantite * prixUnitaire,
        ClientId = 1,
        OrdinateurId = ordinateurId,
        UtilisateurId = 1
    };
}
