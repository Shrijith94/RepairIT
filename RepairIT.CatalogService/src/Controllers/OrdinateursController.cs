using Microsoft.AspNetCore.Mvc;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Exceptions;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdinateursController(IOrdinateurService service, ILogger<OrdinateursController> logger) : ControllerBase
{
    /*
     * GET api/ordinateurs : liste tous les ordinateurs
     * @return Task<ActionResult<List<Ordinateur>>> : 200 avec les ordinateurs
     */
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Ordinateur>>> ObtenirOrdinateurs()
    {
        logger.LogInformation("GET - api/ordinateurs - Récupération de tous les ordinateurs");
        return Ok(await service.ObtenirOrdinateursAsync());
    }

    /*
     * GET api/ordinateurs/{id} : renvoie un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @return Task<ActionResult<Ordinateur>> : 200 avec l'ordinateur, 404 s'il n'existe pas
     */
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Ordinateur>> ObtenirOrdinateur(int id)
    {
        var ordinateur = await service.ObtenirOrdinateurAsync(id);
        if (ordinateur is null)
        {
            logger.LogWarning("GET - api/ordinateurs/{Id} - Ordinateur non trouvé", id);
            return NotFound(new { message = "Ordinateur introuvable" });
        }
        logger.LogInformation("GET - api/ordinateurs/{Id} - Récupération de l'ordinateur", id);
        return Ok(ordinateur);
    }

    /*
     * POST api/ordinateurs : ajoute un ordinateur
     * @param OrdinateurRequest requete : les infos de l'ordinateur
     * @return Task<ActionResult<Ordinateur>> : 201 avec l'ordinateur créé, 400 si les infos sont invalides
     */
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Ordinateur>> CreerOrdinateur(OrdinateurRequest requete)
    {
        var ordinateur = await service.CreerOrdinateurAsync(requete);
        logger.LogInformation("POST - api/ordinateurs - Ajout de l'ordinateur {Id}", ordinateur.Id);
        return CreatedAtAction(nameof(ObtenirOrdinateur), new { id = ordinateur.Id }, ordinateur);
    }

    /*
     * PUT api/ordinateurs/{id} : modifie un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @param OrdinateurRequest requete : les nouvelles infos
     * @return Task<ActionResult<Ordinateur>> : 200 avec l'ordinateur modifié, 400 si les infos sont invalides, 404 s'il n'existe pas
     */
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Ordinateur>> ModifierOrdinateur(int id, OrdinateurRequest requete)
    {
        var ordinateur = await service.ModifierOrdinateurAsync(id, requete);
        if (ordinateur is null)
        {
            logger.LogWarning("PUT - api/ordinateurs/{Id} - Ordinateur non trouvé", id);
            return NotFound(new { message = "Ordinateur introuvable" });
        }
        logger.LogInformation("PUT - api/ordinateurs/{Id} - Modification de l'ordinateur", id);
        return Ok(ordinateur);
    }

    /*
     * PUT api/ordinateurs/{id}/stock : retire une quantité du stock d'un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @param RetirerStockRequest requete : la quantité à retirer
     * @return Task<ActionResult<Ordinateur>> : 200 avec l'ordinateur mis à jour, 400 si la quantité est invalide
     *         ou si le stock est insuffisant, 404 s'il n'existe pas
     */
    [HttpPut("{id}/stock")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Ordinateur>> RetirerStock(int id, RetirerStockRequest requete)
    {
        try
        {
            var ordinateur = await service.RetirerStockAsync(id, requete.Quantite);
            if (ordinateur is null)
            {
                logger.LogWarning("PUT - api/ordinateurs/{Id}/stock - Ordinateur non trouvé", id);
                return NotFound(new { message = "Ordinateur introuvable" });
            }
            logger.LogInformation("PUT - api/ordinateurs/{Id}/stock - {Quantite} retiré(s), {Stock} restant(s)",
                id, requete.Quantite, ordinateur.QuantiteEnStock);
            return Ok(ordinateur);
        }
        catch (StockInsuffisantException e)
        {
            logger.LogWarning("PUT - api/ordinateurs/{Id}/stock - {Message}", id, e.Message);
            return BadRequest(new { message = e.Message });
        }
    }

    /*
     * DELETE api/ordinateurs/{id} : supprime un ordinateur
     * @param int id : l'identifiant de l'ordinateur
     * @return Task<IActionResult> : 204 si supprimé, 404 s'il n'existe pas
     */
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SupprimerOrdinateur(int id)
    {
        var ordinateurSupprime = await service.SupprimerOrdinateurAsync(id);
        if (!ordinateurSupprime)
        {
            logger.LogWarning("DELETE - api/ordinateurs/{Id} - Ordinateur non trouvé", id);
            return NotFound(new { message = "Ordinateur introuvable" });
        }
        logger.LogInformation("DELETE - api/ordinateurs/{Id} - Suppression de l'ordinateur", id);
        return NoContent();
    }
}
