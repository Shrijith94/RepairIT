using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentesController(IVenteService service, ILogger<VentesController> logger) : ControllerBase
{
    /*
     * GET api/ventes : historique des ventes, filtrable par période et par client
     * @param DateTime? dateDebut : premier jour inclus (facultatif)
     * @param DateTime? dateFin : dernier jour inclus (facultatif)
     * @param int? clientId : identifiant du client (facultatif)
     * @return Task<ActionResult<List<Vente>>> : 200 avec les ventes, 400 si la période est invalide
     */
    [HttpGet]
    public async Task<ActionResult<List<Vente>>> ObtenirVentes(DateTime? dateDebut, DateTime? dateFin, int? clientId)
    {
        try
        {
            var ventes = await service.ObtenirVentesAsync(dateDebut, dateFin, clientId);
            logger.LogInformation("GET - api/ventes - Récupération de {Nombre} ventes", ventes.Count);
            return Ok(ventes);
        }
        catch (ArgumentException e)
        {
            logger.LogWarning("GET - api/ventes - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
    }

    /*
     * GET api/ventes/{id} : renvoie une vente
     * @param int id : l'identifiant de la vente
     * @return Task<ActionResult<Vente>> : 200 avec la vente, 404 si elle n'existe pas
     */
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Vente>> ObtenirVente(int id)
    {
        var vente = await service.ObtenirVenteAsync(id);
        if (vente is null)
        {
            logger.LogWarning("GET - api/ventes/{Id} - Vente non trouvée", id);
            return NotFound(new { message = "Vente introuvable" });
        }
        logger.LogInformation("GET - api/ventes/{Id} - Récupération de la vente", id);
        return Ok(vente);
    }

    /*
     * POST api/ventes : enregistre une vente
     * @param VenteRequest requete : les infos de la vente
     * @return Task<ActionResult<Vente>> : 201 avec la vente, 400 si les infos sont invalides, si le stock est insuffisant ou si le client,
     *         l'ordinateur ou l'utilisateur n'existe pas, 503 si un service distant est indisponible
     */
    [HttpPost]
    public async Task<ActionResult<Vente>> EnregistrerVente(VenteRequest requete)
    {
        try
        {
            var vente = await service.EnregistrerVenteAsync(requete);
            logger.LogInformation("POST - api/ventes - Enregistrement de la vente {Id}", vente.Id);
            return CreatedAtAction(nameof(ObtenirVente), new { id = vente.Id }, vente);
        }
        catch (RessourceNonTrouveeException e)
        {
            logger.LogWarning("POST - api/ventes - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
        catch (StockInsuffisantException e)
        {
            logger.LogWarning("POST - api/ventes - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
        catch (HttpRequestException e)
        {
            logger.LogError(e, "POST - api/ventes - Service distant indisponible");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Un service est indisponible, réessayez plus tard" });
        }
    }
}
