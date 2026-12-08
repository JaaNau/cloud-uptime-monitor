namespace UptimeMonitor.Checker.Tests;

internal sealed class StubHttpClientFactory(
    HttpClient httpClient
) : IHttpClientFactory
{
  public HttpClient CreateClient(string name)
  {
    return httpClient;
  }
}
