using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReparationsController(IReparationService service, ILogger<ReparationsController> logger) : ControllerBase
{
    /*
     * GET api/reparations : liste toutes les réparations
     * @return Task<ActionResult<List<Reparation>>> : 200 avec les réparations
     */
    [HttpGet]
    public async Task<ActionResult<List<Reparation>>> ObtenirReparations()
    {
        logger.LogInformation("GET - api/reparations - Récupération de toutes les réparations");
        return Ok(await service.ObtenirReparationsAsync());
    }

    /*
     * GET api/reparations/{id} : renvoie une réparation
     * @param int id : l'identifiant de la réparation
     * @return Task<ActionResult<Reparation>> : 200 avec la réparation, 404 si elle n'existe pas
     */
    [HttpGet("{id}")]
    public async Task<ActionResult<Reparation>> ObtenirReparation(int id)
    {
        var reparation = await service.ObtenirReparationAsync(id);
        if (reparation is null)
        {
            logger.LogWarning("GET - api/reparations/{Id} - Réparation non trouvée", id);
            return NotFound(new { message = "Réparation introuvable" });
        }
        logger.LogInformation("GET - api/reparations/{Id} - Récupération de la réparation", id);
        return Ok(reparation);
    }

    /*
     * POST api/reparations : enregistre une réparation
     * @param ReparationRequest requete : les infos de la réparation
     * @return Task<ActionResult<Reparation>> : 201 avec la réparation, 400 si les infos sont invalides ou si le client,
     *         l'ordinateur ou l'utilisateur n'existe pas, 503 si un service distant est indisponible
     */
    [HttpPost]
    public async Task<ActionResult<Reparation>> EnregistrerReparation(ReparationRequest requete)
    {
        try
        {
            var reparation = await service.EnregistrerReparationAsync(requete);
            logger.LogInformation("POST - api/reparations - Enregistrement de la réparation {Id}", reparation.Id);
            return CreatedAtAction(nameof(ObtenirReparation), new { id = reparation.Id }, reparation);
        }
        catch (RessourceNonTrouveeException e)
        {
            logger.LogWarning("POST - api/reparations - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
        catch (HttpRequestException e)
        {
            logger.LogError(e, "POST - api/reparations - Service distant indisponible");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Un service est indisponible, réessayez plus tard" });
        }
    }

    /*
     * PUT api/reparations/{id}/cloturer : clôture une réparation en cours
     * @param int id : l'identifiant de la réparation
     * @return Task<ActionResult<Reparation>> : 200 avec la réparation, 400 si elle est déjà finie ou archivée, 404 si elle n'existe pas
     */
    [HttpPut("{id}/cloturer")]
    public async Task<ActionResult<Reparation>> CloturerReparation(int id)
    {
        try
        {
            var reparation = await service.CloturerReparationAsync(id);
            if (reparation is null)
            {
                logger.LogWarning("PUT - api/reparations/{Id}/cloturer - Réparation non trouvée", id);
                return NotFound(new { message = "Réparation introuvable" });
            }
            logger.LogInformation("PUT - api/reparations/{Id}/cloturer - Réparation clôturée", id);
            return Ok(reparation);
        }
        catch (InvalidOperationException e)
        {
            logger.LogWarning("PUT - api/reparations/{Id}/cloturer - {Message}", id, e.Message);
            return BadRequest(new { message = e.Message });
        }
    }

    /*
     * PUT api/reparations/{id}/archiver : archive une réparation terminée, livrée ou annulée
     * @param int id : l'identifiant de la réparation
     * @return Task<ActionResult<Reparation>> : 200 avec la réparation, 400 si elle n'est pas finie ou déjà archivée, 404 si elle n'existe pas
     */
    [HttpPut("{id}/archiver")]
    public async Task<ActionResult<Reparation>> ArchiverReparation(int id)
    {
        try
        {
            var reparation = await service.ArchiverReparationAsync(id);
            if (reparation is null)
            {
                logger.LogWarning("PUT - api/reparations/{Id}/archiver - Réparation non trouvée", id);
                return NotFound(new { message = "Réparation introuvable" });
            }
            logger.LogInformation("PUT - api/reparations/{Id}/archiver - Réparation archivée", id);
            return Ok(reparation);
        }
        catch (InvalidOperationException e)
        {
            logger.LogWarning("PUT - api/reparations/{Id}/archiver - {Message}", id, e.Message);
            return BadRequest(new { message = e.Message });
        }
    }
}
