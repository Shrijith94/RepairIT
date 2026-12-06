using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Models;

namespace RepairIT.Tests;

public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> _service = new();
    private readonly ReparationsController _controller;

    public ReparationsControllerTests()
    {
        _controller = new ReparationsController(_service.Object, NullLogger<ReparationsController>.Instance);
    }

    [Fact]
    public async Task UneReparationQuiNExistePasRenvoie404()
    {
        _service.Setup(s => s.ObtenirReparationAsync(42)).ReturnsAsync((Reparation?)null);

        var resultat = await _controller.ObtenirReparation(42);

        resultat.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task ArchiverUneReparationEnCoursRenvoie400()
    {
        _service.Setup(s => s.ArchiverReparationAsync(1)).ThrowsAsync(new InvalidOperationException());

        var resultat = await _controller.ArchiverReparation(1);

        resultat.Result.Should().BeOfType<BadRequestObjectResult>();
    }
}