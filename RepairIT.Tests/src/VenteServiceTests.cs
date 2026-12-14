using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.Tests;

public class VenteServiceTests
{
    private readonly SalesDbContext _context = new(
        new DbContextOptionsBuilder<SalesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private readonly VenteService _service;

    private readonly VenteRequest _deuxPortables = new()
    {
        Quantite = 2,
        PrixUnitaire = 489.50m,
        ClientId = 1,
        OrdinateurId = 3,
        UtilisateurId = 2
    };

    public VenteServiceTests()
    {
        _service = new VenteService(_context);
    }

    [Fact]
    public async Task EnregistrerUneVenteCalculeLeMontant()
    {
        var vente = await _service.EnregistrerVenteAsync(_deuxPortables);

        vente.Montant.Should().Be(979m);
        vente.DateVente.Kind.Should().Be(DateTimeKind.Utc);
        (await _service.ObtenirVenteAsync(vente.Id)).Should().BeEquivalentTo(_deuxPortables);
    }

    [Fact]
    public async Task ObtenirUneVenteQuiNExistePas()
    {
        (await _service.ObtenirVenteAsync(42)).Should().BeNull();
    }

    [Fact]
    public async Task ObtenirLesVentesDeLaPlusRecenteALaPlusAncienne()
    {
        await AjouterVentesAsync(NouvelleVente(new DateTime(2026, 11, 3)), NouvelleVente(new DateTime(2026, 12, 12)), NouvelleVente(new DateTime(2026, 12, 1)));

        var ventes = await _service.ObtenirVentesAsync();

        ventes.Should().HaveCount(3).And.BeInDescendingOrder(v => v.DateVente);
    }

    [Fact]
    public async Task FiltrerLesVentesParPeriodeEnIncluantLeDernierJour()
    {
        await AjouterVentesAsync(
            NouvelleVente(new DateTime(2026, 11, 30, 23, 0, 0)),
            NouvelleVente(new DateTime(2026, 12, 1, 9, 0, 0)),
            NouvelleVente(new DateTime(2026, 12, 8, 18, 30, 0)),
            NouvelleVente(new DateTime(2026, 12, 9, 0, 0, 0)));

        var ventes = await _service.ObtenirVentesAsync(new DateTime(2026, 12, 1), new DateTime(2026, 12, 8));

        ventes.Select(v => v.DateVente.Day).Should().Equal(8, 1);
    }

    [Fact]
    public async Task FiltrerLesVentesParClient()
    {
        await AjouterVentesAsync(NouvelleVente(new DateTime(2026, 12, 1), clientId: 1), NouvelleVente(new DateTime(2026, 12, 2), clientId: 2));

        var ventes = await _service.ObtenirVentesAsync(clientId: 2);

        ventes.Should().ContainSingle().Which.ClientId.Should().Be(2);
    }

    [Fact]
    public async Task OnNePeutPasFiltrerAvecUneDateDeDebutApresLaDateDeFin()
    {
        var obtenir = () => _service.ObtenirVentesAsync(new DateTime(2026, 12, 10), new DateTime(2026, 12, 1));

        await obtenir.Should().ThrowAsync<ArgumentException>();
    }

    private async Task AjouterVentesAsync(params Vente[] ventes)
    {
        _context.Ventes.AddRange(ventes);
        await _context.SaveChangesAsync();
    }

    private static Vente NouvelleVente(DateTime date, int clientId = 1) => new()
    {
        DateVente = DateTime.SpecifyKind(date, DateTimeKind.Utc),
        Quantite = 1,
        PrixUnitaire = 100m,
        Montant = 100m,
        ClientId = clientId,
        OrdinateurId = 1,
        UtilisateurId = 1
    };
}
