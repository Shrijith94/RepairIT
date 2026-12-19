using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Exceptions;
using RepairIT.Tests.Fakes;

namespace RepairIT.Tests;
public class ReparationServiceTests
{
    private readonly FauxHttpMessageHandler _handler = new();
    private readonly ReparationService _service;

    public ReparationServiceTests()
    {
        _service = new ReparationService(
            new RepairDbContext(new DbContextOptionsBuilder<RepairDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options),
            new FausseHttpClientFactory(_handler));
    }

    private readonly ReparationRequest _ecran = new()
    {
        Type = TypeReparation.ChangementEcran,
        Description = "Remplacement de l'écran",
        Montant = 120m,
        ClientId = 1,
        OrdinateurId = 3,
        UtilisateurId = 1
    };

    [Fact]
    public async Task EnregistrerUneReparation()
    {
        var reparation = await _service.EnregistrerReparationAsync(_ecran);

        reparation.Statut.Should().Be(StatutReparation.EnAttente);
        reparation.OrdinateurId.Should().Be(3);
    }

    [Fact]
    public async Task CloturerPuisArchiverUneReparation()
    {
        var reparation = await _service.EnregistrerReparationAsync(_ecran);

        await _service.CloturerReparationAsync(reparation.Id);
        await _service.ArchiverReparationAsync(reparation.Id);

        reparation.Statut.Should().Be(StatutReparation.Termine);
        reparation.EstArchivee.Should().BeTrue();
        reparation.DateCloture.Should().NotBeNull();
    }

    [Fact]
    public async Task OnNePeutPasArchiverUneReparationPasFinie()
    {
        var reparation = await _service.EnregistrerReparationAsync(_ecran);

        var refuse = false;
        try
        {
            await _service.ArchiverReparationAsync(reparation.Id);
        }
        catch (InvalidOperationException)
        {
            refuse = true;
        }

        refuse.Should().BeTrue();
    }

    [Fact]
    public async Task ObtenirLesReparationsDeLaPlusRecenteALaPlusAncienne()
    {
        await _service.EnregistrerReparationAsync(_ecran);
        await _service.EnregistrerReparationAsync(_ecran);

        var reparations = await _service.ObtenirReparationsAsync();

        reparations.Should().HaveCount(2).And.BeInDescendingOrder(r => r.DateDepot);
    }

    [Fact]
    public async Task OnNePeutPasCloturerUneReparationDejaTerminee()
    {
        var reparation = await _service.EnregistrerReparationAsync(_ecran);
        await _service.CloturerReparationAsync(reparation.Id);

        var cloturer = () => _service.CloturerReparationAsync(reparation.Id);

        await cloturer.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task CloturerUneReparationQuiNExistePas()
    {
        (await _service.CloturerReparationAsync(42)).Should().BeNull();
    }

    [Fact]
    public async Task ArchiverUneReparationQuiNExistePas()
    {
        (await _service.ArchiverReparationAsync(42)).Should().BeNull();
    }

    [Fact]
    public async Task OnNePeutPasEnregistrerUneReparationSiLeClientNExistePas()
    {
        _handler.Introuvable("api/clients/1");

        var enregistrer = () => _service.EnregistrerReparationAsync(_ecran);

        await enregistrer.Should().ThrowAsync<ClientNonTrouveException>().WithMessage("Le client 1 n'existe pas");
    }

    [Fact]
    public async Task OnNePeutPasEnregistrerUneReparationSiLOrdinateurNExistePas()
    {
        _handler.Introuvable("api/ordinateurs/3");

        var enregistrer = () => _service.EnregistrerReparationAsync(_ecran);

        await enregistrer.Should().ThrowAsync<OrdinateurNonTrouveException>().WithMessage("L'ordinateur 3 n'existe pas");
    }

    [Fact]
    public async Task OnNePeutPasEnregistrerUneReparationSiLUtilisateurNExistePas()
    {
        _handler.Introuvable("api/utilisateurs/1");

        var enregistrer = () => _service.EnregistrerReparationAsync(_ecran);

        await enregistrer.Should().ThrowAsync<UtilisateurNonTrouveException>().WithMessage("L'utilisateur 1 n'existe pas");
    }
}
