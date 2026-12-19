using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Exceptions;

namespace RepairIT.Tests;

public class OrdinateurServiceTests
{
    private readonly CatalogDbContext _context;
    private readonly OrdinateurService _service;

    public OrdinateurServiceTests()
    {
        _context = CreerContexte();
        _service = new OrdinateurService(_context);
    }

    private static CatalogDbContext CreerContexte()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new CatalogDbContext(options);
    }

    private static OrdinateurRequest CreerRequeteOrdinateur(string nom = "MacBook Air")
    {
        return new OrdinateurRequest
        {
            Nom = nom,
            Marque = "Apple",
            Processeur = "Apple M1",
            RamGo = 8,
            StockageGo = 256,
            Type = TypeOrdinateur.Portable,
            Etat = EtatOrdinateur.Neuf,
            Prix = 999m,
            QuantiteEnStock = 10
        };
    }

    [Fact]
    public async Task CreerOrdinateur()
    {
        var requete = CreerRequeteOrdinateur();

        var ordinateur = await _service.CreerOrdinateurAsync(requete);
        var resultat = await _service.ObtenirOrdinateurAsync(ordinateur.Id);

        ordinateur.Id.Should().NotBe(0);
        resultat.Should().NotBeNull();
        resultat.Should().BeEquivalentTo(requete);
        resultat!.DateAjout.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task ObtenirOrdinateurs()
    {
        await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur("MacBook Air"));
        await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur("Dell XPS 13"));
        await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur("HP EliteDesk"));

        var resultat = await _service.ObtenirOrdinateursAsync();

        resultat.Select(o => o.Nom).Should().Equal( "MacBook Air", "Dell XPS 13", "HP EliteDesk");
    }

    [Fact]
    public async Task ObtenirOrdinateurNullSiLOrdinateurNExistePas()
    {
        var resultat = await _service.ObtenirOrdinateurAsync(42);

        resultat.Should().BeNull();
    }

    [Fact]
    public async Task ModifierOrdinateurMetAJourLesChamps()
    {
        var ordinateur = await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur());
        var modification = CreerRequeteOrdinateur("Dell XPS 15");
        modification.Prix = 1599m;
        modification.Etat = EtatOrdinateur.Reconditionne;

        await _service.ModifierOrdinateurAsync(ordinateur.Id, modification);
        var resultat = await _service.ObtenirOrdinateurAsync(ordinateur.Id);

        resultat.Should().BeEquivalentTo(modification);
    }

    [Fact]
    public async Task ModifierOrdinateurRetourneNullSiLOrdinateurNExistePas()
    {
        var resultat = await _service.ModifierOrdinateurAsync(42, CreerRequeteOrdinateur());

        resultat.Should().BeNull();
    }

    [Fact]
    public async Task SupprimerOrdinateurRetourneTrue()
    {
        var ordinateur = await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur());

        var resultatSuppression = await _service.SupprimerOrdinateurAsync(ordinateur.Id);
        var resultat = await _service.ObtenirOrdinateurAsync(ordinateur.Id);

        resultatSuppression.Should().BeTrue();
        resultat.Should().BeNull();
    }

    [Fact]
    public async Task SupprimerOrdinateurRetourneFalseSiLOrdinateurNExistePas()
    {
        var resultatSuppression = await _service.SupprimerOrdinateurAsync(42);
        resultatSuppression.Should().BeFalse();

        var resultat = await _service.ObtenirOrdinateurAsync(42);
        resultat.Should().BeNull();
    }

    [Fact]
    public async Task RetirerStockDiminueLaQuantiteEnStock()
    {
        var ordinateur = await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur());
        var stockInitial = ordinateur.QuantiteEnStock;

        var resultat = await _service.RetirerStockAsync(ordinateur.Id, 2);

        resultat!.QuantiteEnStock.Should().Be(stockInitial - 2);
    }

    [Fact]
    public async Task OnNePeutPasRetirerPlusQueLeStock()
    {
        var ordinateur = await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur());

        var retirer = () => _service.RetirerStockAsync(ordinateur.Id, ordinateur.QuantiteEnStock + 1);

        await retirer.Should().ThrowAsync<StockInsuffisantException>();
    }

    [Fact]
    public async Task RetirerStockRetourneNullSiLOrdinateurNExistePas()
    {
        (await _service.RetirerStockAsync(42, 1)).Should().BeNull();
    }

    [Fact]
    public async Task AjouterStockAugmenteLaQuantiteEnStock()
    {
        var ordinateur = await _service.CreerOrdinateurAsync(CreerRequeteOrdinateur());
        var stockInitial = ordinateur.QuantiteEnStock;

        var resultat = await _service.AjouterStockAsync(ordinateur.Id, 3);

        resultat!.QuantiteEnStock.Should().Be(stockInitial + 3);
    }

    [Fact]
    public async Task AjouterStockRetourneNullSiLOrdinateurNExistePas()
    {
        (await _service.AjouterStockAsync(42, 1)).Should().BeNull();
    }
}
