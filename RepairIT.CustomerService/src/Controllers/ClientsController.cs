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
    /*
     * GET api/clients : liste tous les clients
     * @return Task<ActionResult<List<Client>>> : 200 avec les clients
     */
    [HttpGet]
    public async Task<ActionResult<List<Client>>> ObtenirClients()
    {
        logger.LogInformation("GET - api/clients - Récupération de tous les clients");
        return Ok(await service.ObtenirClientsAsync());
    }

    /*
     * GET api/clients/{id} : renvoie un client
     * @param int id : l'identifiant du client
     * @return Task<ActionResult<Client>> : 200 avec le client, 404 s'il n'existe pas
     */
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

    /*
     * POST api/clients : crée un client
     * @param ClientRequest requete : les infos du client
     * @return Task<ActionResult<Client>> : 201 avec le client créé, 400 si les infos sont invalides
     */
    [HttpPost]
    public async Task<ActionResult<Client>> CreerClient(ClientRequest requete)
    {
        var client = await service.CreerClientAsync(requete);
        logger.LogInformation("POST - api/clients - Ajout du client {Id}", client.Id);
        return CreatedAtAction(nameof(ObtenirClient), new { id = client.Id }, client);
    }

    /*
     * PUT api/clients/{id} : modifie un client
     * @param int id : l'identifiant du client
     * @param ClientRequest requete : les nouvelles infos
     * @return Task<ActionResult<Client>> : 200 avec le client modifié, 400 si les infos sont invalides, 404 s'il n'existe pas
     */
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

    /*
     * GET api/clients/export : télécharge les clients en CSV
     * @return Task<IActionResult> : 200 avec le fichier clients.csv
     */
    [HttpGet("export")]
    public async Task<IActionResult> ExporterClients()
    {
        var csv = await service.ExporterClientsCsvAsync();
        logger.LogInformation("GET - api/clients/export - Export CSV des clients");
        // Préambule UTF-8 (BOM) pour qu'Excel affiche correctement les accents
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", "clients.csv");
    }
}