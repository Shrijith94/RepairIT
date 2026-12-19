using System.Net;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Models;
using RepairIT.Tests.Fakes;

namespace RepairIT.Tests;

public class VenteServiceTests
{
    private readonly SalesDbContext _context = new(
        new DbContextOptionsBuilder<SalesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private readonly VenteService _service;

    private readonly VenteRequest _deuxPortables = new()
    {
        Quantite = 2,
        ClientId = 1,
        OrdinateurId = 3,
        UtilisateurId = 2
    };

    private readonly FauxHttpMessageHandler _handler = new();

    public VenteServiceTests()
    {
        _handler.Repondre("api/ordinateurs/3", OrdinateurEnStock(prix: 489.50m, quantiteEnStock: 8));
        _service = new VenteService(_context, new FausseHttpClientFactory(_handler), NullLogger<VenteService>.Instance);
    }

    private static Ordinateur OrdinateurEnStock(decimal prix, int quantiteEnStock) => new()
    {
        Id = 3,
        Nom = "HP EliteDesk 800",
        Prix = prix,
        QuantiteEnStock = quantiteEnStock
    };

    [Fact]
    public async Task EnregistrerUneVenteCalculeLeMontant()
    {
        var vente = await _service.EnregistrerVenteAsync(_deuxPortables);

        vente.PrixUnitaire.Should().Be(489.50m);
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

    [Fact]
    public async Task OnNePeutPasEnregistrerUneVenteSiLeClientNExistePas()
    {
        _handler.Introuvable("api/clients/1");

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<ClientNonTrouveException>().WithMessage("Le client 1 n'existe pas");
    }

    [Fact]
    public async Task OnNePeutPasEnregistrerUneVenteSiLOrdinateurNExistePas()
    {
        _handler.Introuvable("api/ordinateurs/3");

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<OrdinateurNonTrouveException>().WithMessage("L'ordinateur 3 n'existe pas");
    }

    [Fact]
    public async Task OnNePeutPasEnregistrerUneVenteSiLUtilisateurNExistePas()
    {
        _handler.Introuvable("api/utilisateurs/2");

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<UtilisateurNonTrouveException>().WithMessage("L'utilisateur 2 n'existe pas");
    }

    [Fact]
    public async Task EnregistrerUneVenteUtiliseLePrixDuCatalogue()
    {
        _handler.Repondre("api/ordinateurs/3", OrdinateurEnStock(prix: 1000m, quantiteEnStock: 8));

        var vente = await _service.EnregistrerVenteAsync(_deuxPortables);

        vente.PrixUnitaire.Should().Be(1000m);
        vente.Montant.Should().Be(2000m);
    }

    [Fact]
    public async Task EnregistrerUneVenteRetireLaQuantiteDuStock()
    {
        await _service.EnregistrerVenteAsync(_deuxPortables);

        _handler.Requetes.Should().Contain("PUT api/ordinateurs/3/stock/retirer");
    }

    [Fact]
    public async Task OnNePeutPasVendrePlusQueLeStock()
    {
        _handler.Repondre("api/ordinateurs/3", OrdinateurEnStock(prix: 489.50m, quantiteEnStock: 1));

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<StockInsuffisantException>()
            .WithMessage("Stock insuffisant pour l'ordinateur 3 : 2 demandé(s), 1 en stock");
        _handler.Requetes.Should().NotContain("PUT api/ordinateurs/3/stock/retirer");
        _context.Ventes.Should().BeEmpty();
    }

    [Fact]
    public async Task OnNeVendPasSiLeCatalogueRefuseLeRetraitDuStock()
    {
        _handler.Repondre("api/ordinateurs/3/stock/retirer", null, HttpStatusCode.BadRequest);

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<StockInsuffisantException>();
        _context.Ventes.Should().BeEmpty();
    }

    [Fact]
    public async Task RemettreLeStockSiLaVenteNePeutPasEtreEnregistree()
    {
        await _context.DisposeAsync();

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<ObjectDisposedException>();
        _handler.Requetes.Should().ContainInOrder("PUT api/ordinateurs/3/stock/retirer", "PUT api/ordinateurs/3/stock/ajouter");
    }

    [Fact]
    public async Task GarderLErreurDOrigineSiLeStockNePeutPasEtreRemis()
    {
        _handler.Repondre("api/ordinateurs/3/stock/ajouter", null, HttpStatusCode.InternalServerError);
        await _context.DisposeAsync();

        var enregistrer = () => _service.EnregistrerVenteAsync(_deuxPortables);

        await enregistrer.Should().ThrowAsync<ObjectDisposedException>();
        _handler.Requetes.Should().ContainInOrder("PUT api/ordinateurs/3/stock/retirer", "PUT api/ordinateurs/3/stock/ajouter");
    }
}
