using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.Tests;

public class ClientServiceTests
{
    private readonly ClientService _service = new(new CustomerDbContext(
        new DbContextOptionsBuilder<CustomerDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options));

    private readonly ClientRequest _shrijith = new()
    {
        Nom = "Santhakumar",
        Prenom = "Shrijith",
        Telephone = "0612126342",
        AdressePostale = "14 rue de la Guerre, 75018 Paris",
        Email = "santhakumar@example.com"
    };

    private readonly ClientRequest _leonardo = new()
    {
        Nom = "Molawka",
        Prenom = "Leonardo",
        Telephone = "0796325418",
        AdressePostale = "39 avenue du Retour, 94800 Villejuif"
    };

    [Fact]
    public async Task CreerUnClient()
    {
        var client = await _service.CreerClientAsync(_shrijith);

        (await _service.ObtenirClientAsync(client.Id)).Should().BeEquivalentTo(_shrijith);
    }

    [Fact]
    public async Task ModifierUnClient()
    {
        var client = await _service.CreerClientAsync(_shrijith);

        var modifie = await _service.ModifierClientAsync(client.Id, _leonardo);

        modifie.Should().BeEquivalentTo(_leonardo);
    }
    [Fact]
    public async Task ModifierUnClientQuiNExistePas()
    {
        (await _service.ModifierClientAsync(42, _leonardo)).Should().BeNull();
    }

    [Fact]
    public async Task ExporterLesClientsEnCsv()
    {
        await _service.CreerClientAsync(_shrijith);
        await _service.CreerClientAsync(_leonardo);

        var csv = await _service.ExporterClientsCsvAsync();

        csv.Should().StartWith("Id;Nom;Prenom").And.Contain("Santhakumar").And.Contain("Molawka");
    }

    [Fact]
    public async Task ExporterUnClientAvecPointVirguleEtGuillemets()
    {
        _leonardo.AdressePostale = "Bât. A; 3e étage";
        _leonardo.Nom = "Molawka \"Leo\"";
        await _service.CreerClientAsync(_leonardo);

        var csv = await _service.ExporterClientsCsvAsync();

        csv.Should().Contain("\"Bât. A; 3e étage\"").And.Contain("\"Molawka \"\"Leo\"\"\"");
    }
}