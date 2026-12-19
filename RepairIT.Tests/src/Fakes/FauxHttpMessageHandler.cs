using System.Net;
using System.Net.Http.Json;

namespace RepairIT.Tests.Fakes;

/*
 * Simule les réponses des autres services : 200 sans contenu par défaut, 404 pour les URL déclarées introuvables,
 * ou une réponse choisie (statut et contenu JSON) pour les URL déclarées avec Repondre
 */
public class FauxHttpMessageHandler : HttpMessageHandler
{
    private readonly HashSet<string> _introuvables = [];
    private readonly Dictionary<string, (HttpStatusCode Statut, object? Contenu)> _reponses = [];

    /*
     * Les requêtes reçues, sous la forme "METHODE url", par exemple "PUT api/ordinateurs/3/stock/retirer"
     */
    public List<string> Requetes { get; } = [];

    /*
     * Déclare une URL relative comme introuvable (404)
     * @param string url : l'URL relative, par exemple "api/clients/1"
     */
    public void Introuvable(string url) => _introuvables.Add(url);

    /*
     * Définit la réponse renvoyée pour une URL relative
     * @param string url : l'URL relative, par exemple "api/ordinateurs/3"
     * @param object? contenu : l'objet renvoyé en JSON (facultatif)
     * @param HttpStatusCode statut : le code de la réponse, 200 par défaut
     */
    public void Repondre(string url, object? contenu, HttpStatusCode statut = HttpStatusCode.OK) =>
        _reponses[url] = (statut, contenu);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!.AbsolutePath.TrimStart('/');
        Requetes.Add($"{request.Method} {url}");

        if (_introuvables.Contains(url))
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }
        if (_reponses.TryGetValue(url, out var reponse))
        {
            return Task.FromResult(new HttpResponseMessage(reponse.Statut)
            {
                Content = reponse.Contenu is null ? null : JsonContent.Create(reponse.Contenu)
            });
        }
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
