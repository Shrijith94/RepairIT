using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatistiquesController(IStatistiquesVenteService service, ILogger<StatistiquesController> logger) : ControllerBase
{
    /*
     * GET api/statistiques/chiffre-affaires : chiffre d'affaires total et par mois
     * @return Task<ActionResult<ChiffreAffaires>> : 200 avec le chiffre d'affaires
     */
    [HttpGet("chiffre-affaires")]
    public async Task<ActionResult<ChiffreAffaires>> ObtenirChiffreAffaires()
    {
        var chiffreAffaires = await service.ObtenirChiffreAffairesAsync();
        logger.LogInformation("GET - api/statistiques/chiffre-affaires - Récupération du chiffre d'affaires");
        return Ok(chiffreAffaires);
    }

    /*
     * GET api/statistiques/chiffre-affaires/export : télécharge le chiffre d'affaires en CSV
     * @return Task<IActionResult> : 200 avec le fichier chiffre-affaires.csv
     */
    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExporterChiffreAffaires()
    {
        var csv = await service.ExporterChiffreAffairesCsvAsync();
        logger.LogInformation("GET - api/statistiques/chiffre-affaires/export - Export CSV du chiffre d'affaires");
        return FichierCsv(csv, "chiffre-affaires.csv");
    }

    /*
     * GET api/statistiques/top-produits : produits les plus vendus
     * @param int nombre : le nombre de produits à renvoyer
     * @return Task<ActionResult<List<TopProduit>>> : 200 avec les produits, 400 si le nombre est invalide
     */
    [HttpGet("top-produits")]
    public async Task<ActionResult<List<TopProduit>>> ObtenirTopProduits([FromQuery] int nombre = 5)
    {
        try
        {
            var produits = await service.ObtenirTopProduitsAsync(nombre);
            logger.LogInformation("GET - api/statistiques/top-produits - Récupération de {Nombre} produits", produits.Count);
            return Ok(produits);
        }
        catch (ArgumentOutOfRangeException e)
        {
            logger.LogWarning("GET - api/statistiques/top-produits - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
    }

    /*
     * GET api/statistiques/top-produits/export : télécharge les produits les plus vendus en CSV
     * @param int nombre : le nombre de produits à exporter
     * @return Task<IActionResult> : 200 avec le fichier top-produits.csv, 400 si le nombre est invalide
     */
    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExporterTopProduits([FromQuery] int nombre = 5)
    {
        try
        {
            var csv = await service.ExporterTopProduitsCsvAsync(nombre);
            logger.LogInformation("GET - api/statistiques/top-produits/export - Export CSV du top produits");
            return FichierCsv(csv, "top-produits.csv");
        }
        catch (ArgumentOutOfRangeException e)
        {
            logger.LogWarning("GET - api/statistiques/top-produits/export - {Message}", e.Message);
            return BadRequest(new { message = e.Message });
        }
    }

    /*
     * GET api/statistiques : statistiques du tableau de bord
     * @return Task<ActionResult<StatistiquesVentes>> : 200 avec les statistiques
     */
    [HttpGet]
    public async Task<ActionResult<StatistiquesVentes>> ObtenirStatistiques()
    {
        var statistiques = await service.ObtenirStatistiquesAsync();
        logger.LogInformation("GET - api/statistiques - Récupération des statistiques de ventes");
        return Ok(statistiques);
    }

    private IActionResult FichierCsv(string csv, string nomFichier)
    {
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", nomFichier);
    }
}
