using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RepairIT.Shared.Extensions;

public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions OptionsJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /*
     * Indique si une ressource existe dans un autre service
     * @param HttpClient client : le client du service à interroger
     * @param string url : l'URL relative de la ressource
     * @return Task<bool> : true si le service répond 200, false s'il répond 404
     * @throws HttpRequestException : si le service est indisponible ou renvoie une autre erreur
     */
    public static async Task<bool> ExisteAsync(this HttpClient client, string url)
    {
        var reponse = await client.GetAsync(url);
        if (reponse.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
        reponse.EnsureSuccessStatusCode();
        return true;
    }

    /*
     * Récupère une ressource d'un autre service
     * @param HttpClient client : le client du service à interroger
     * @param string url : l'URL relative de la ressource
     * @return Task<T?> : la ressource, ou null si le service répond 404
     * @throws HttpRequestException : si le service est indisponible ou renvoie une autre erreur
     */
    public static async Task<T?> ObtenirAsync<T>(this HttpClient client, string url) where T : class
    {
        var reponse = await client.GetAsync(url);
        if (reponse.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        reponse.EnsureSuccessStatusCode();
        return await reponse.Content.ReadFromJsonAsync<T>(OptionsJson);
    }
}
