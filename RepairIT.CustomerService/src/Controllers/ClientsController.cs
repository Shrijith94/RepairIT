using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController(IClientService service, ILogger<ClientsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Client>>> ObtenirClients()
    {
        logger.LogInformation("GET - api/clients - Récupération de tous les clients");
        return Ok(await service.ObtenirClientsAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> ObtenirClient(int id)
    {
        var client = await service.ObtenirClientAsync(id);
        if (client is null)
        {
            logger.LogWarning("GET - api/clients/{Id} - Client non trouvé", id);
            return NotFound(new { message = "Client introuvable" });
        }
        logger.LogInformation("GET - api/clients/{Id} - Récupération du client", id);
        return Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<Client>> CreerClient(ClientRequest requete)
    {
        var client = await service.CreerClientAsync(requete);
        logger.LogInformation("POST - api/clients - Ajout du client {Id}", client.Id);
        return CreatedAtAction(nameof(ObtenirClient), new { id = client.Id }, client);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Client>> ModifierClient(int id, ClientRequest requete)
    {
        var client = await service.ModifierClientAsync(id, requete);
        if (client is null)
        {
            logger.LogWarning("PUT - api/clients/{Id} - Client non trouvé", id);
            return NotFound(new { message = "Client introuvable" });
        }
        logger.LogInformation("PUT - api/clients/{Id} - Modification du client", id);
        return Ok(client);
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExporterClients()
    {
        var csv = await service.ExporterClientsCsvAsync();
        logger.LogInformation("GET - api/clients/export - Export CSV des clients");
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", "clients.csv");
    }
}