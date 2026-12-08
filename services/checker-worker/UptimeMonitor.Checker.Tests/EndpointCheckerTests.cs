using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using UptimeMonitor.Checker.Contracts;
using UptimeMonitor.Checker.Services;

namespace UptimeMonitor.Checker.Tests;

public sealed class EndpointCheckerTests
{
  [Fact]
  public async Task ExpectedStatusCode_ReturnsSuccessfulResult()
  {
    using var httpClient = CreateHttpClient(
        (_, _) => Task.FromResult(
            new HttpResponseMessage(
                HttpStatusCode.OK)));

    var checker = CreateChecker(httpClient);
    var monitor = CreateMonitor(
        expectedStatusCode: 200);

    var result = await checker.CheckAsync(
        monitor,
        CancellationToken.None);

    Assert.True(result.Success);
    Assert.Equal(200, result.StatusCode);
    Assert.Null(result.ErrorType);
    Assert.Null(result.ErrorMessage);
    Assert.True(result.ResponseTimeMs >= 0);
  }

  [Fact]
  public async Task UnexpectedStatusCode_ReturnsFailedResult()
  {
    using var httpClient = CreateHttpClient(
        (_, _) => Task.FromResult(
            new HttpResponseMessage(
                HttpStatusCode.InternalServerError)));

    var checker = CreateChecker(httpClient);
    var monitor = CreateMonitor(
        expectedStatusCode: 200);

    var result = await checker.CheckAsync(
        monitor,
        CancellationToken.None);

    Assert.False(result.Success);
    Assert.Equal(500, result.StatusCode);
    Assert.Equal(
        "unexpected_status",
        result.ErrorType);

    Assert.Contains(
        "Expected HTTP 200",
        result.ErrorMessage);

    Assert.Contains(
        "received HTTP 500",
        result.ErrorMessage);
  }

  [Fact]
  public async Task RequestTimeout_ReturnsTimeoutResult()
  {
    using var httpClient = CreateHttpClient(
        async (_, cancellationToken) =>
        {
          await Task.Delay(
                  Timeout.InfiniteTimeSpan,
                  cancellationToken);

          return new HttpResponseMessage(
                  HttpStatusCode.OK);
        });

    var checker = CreateChecker(httpClient);
    var monitor = CreateMonitor(
        timeoutSeconds: 1);

    var result = await checker.CheckAsync(
        monitor,
        CancellationToken.None);

    Assert.False(result.Success);
    Assert.Null(result.StatusCode);
    Assert.Equal(
        "timeout",
        result.ErrorType);

    Assert.Contains(
        "timed out",
        result.ErrorMessage);

    Assert.True(result.ResponseTimeMs >= 900);
  }

  [Fact]
  public async Task HttpRequestFailure_ReturnsErrorResult()
  {
    using var httpClient = CreateHttpClient(
        (_, _) => throw new HttpRequestException(
            "Connection refused"));

    var checker = CreateChecker(httpClient);
    var monitor = CreateMonitor();

    var result = await checker.CheckAsync(
        monitor,
        CancellationToken.None);

    Assert.False(result.Success);
    Assert.Null(result.StatusCode);
    Assert.Equal(
        "http_request_error",
        result.ErrorType);

    Assert.Contains(
        "Connection refused",
        result.ErrorMessage);
  }

  private static EndpointChecker CreateChecker(
      HttpClient httpClient)
  {
    var factory =
        new StubHttpClientFactory(httpClient);

    return new EndpointChecker(
        factory,
        NullLogger<EndpointChecker>.Instance);
  }

  private static HttpClient CreateHttpClient(
      Func<
          HttpRequestMessage,
          CancellationToken,
          Task<HttpResponseMessage>> handler)
  {
    return new HttpClient(
        new StubHttpMessageHandler(handler));
  }

  private static MonitorResponse CreateMonitor(
      int expectedStatusCode = 200,
      int timeoutSeconds = 5)
  {
    return new MonitorResponse(
        Id: Guid.NewGuid(),
        Name: "Endpoint Checker Test",
        Url: "https://example.com",
        IntervalSeconds: 60,
        TimeoutSeconds: timeoutSeconds,
        ExpectedStatusCode:
            expectedStatusCode,
        Enabled: true,
        Status: "pending",
        CreatedAt: DateTimeOffset.UtcNow,
        LastCheckedAt: null);
  }
}
