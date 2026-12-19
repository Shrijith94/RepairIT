namespace RepairIT.Tests.Fakes;

public class FausseHttpClientFactory(FauxHttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) =>
        new(handler, disposeHandler: false) { BaseAddress = new Uri("http://faux-service/") };
}
