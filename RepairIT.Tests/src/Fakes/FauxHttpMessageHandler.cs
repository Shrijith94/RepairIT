using System.Net;

namespace RepairIT.Tests.Fakes;

public class FauxHttpMessageHandler : HttpMessageHandler
{
    private readonly HashSet<string> _introuvables = [];

    /*
     * Déclare une URL relative comme introuvable (404)
     * @param string url : l'URL relative, par exemple "api/clients/1"
     */
    public void Introuvable(string url) => _introuvables.Add(url);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!.AbsolutePath.TrimStart('/');
        var statut = _introuvables.Contains(url) ? HttpStatusCode.NotFound : HttpStatusCode.OK;
        return Task.FromResult(new HttpResponseMessage(statut));
    }
}
