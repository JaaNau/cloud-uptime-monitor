using System.Net;
using System.Net.Http.Json;
using UptimeMonitor.Api.Contracts;
using UptimeMonitor.Api.Models;

namespace UptimeMonitor.Api.Tests;

public sealed class CheckResultEndpointTests : IClassFixture<MonitorApiFactory>
{
  private readonly HttpClient _client;

  public CheckResultEndpointTests(MonitorApiFactory factory)
  {
    _client = factory.CreateClient();
  }

  [Fact]
  public async Task RecordSuccessfulCheck_ReturnsCreated()
  {
    var monitor = await CreateMonitor();

    var request = new RecordCheckResultRequest(
        Success: true,
        StatusCode: 200,
        ResponseTimeMs: 142,
        ErrorType: null,
        ErrorMessage: null,
        CheckedAt: DateTimeOffset.UtcNow
    );

    var response = await _client.PostAsJsonAsync($"/api/v1/monitors/{monitor.Id}/checks", request);

    var responseBody =
    await response.Content.ReadAsStringAsync();

    Assert.True(
        response.IsSuccessStatusCode,
        $"Expected success but received "
        + $"{(int)response.StatusCode}: {responseBody}");

    Assert.Equal(
        HttpStatusCode.Created,
        response.StatusCode);

    var checkResult =
        await response.Content
        .ReadFromJsonAsync<CheckResultResponse>();

    Assert.NotNull(checkResult);
    Assert.Equal(monitor.Id, checkResult.MonitorId);
    Assert.True(checkResult.Success);
    Assert.Equal(200, checkResult.StatusCode);
    Assert.Equal(142, checkResult.ResponseTimeMs);
  }

  [Fact]
  public async Task RecordedCheck_updatesMonitorStatus()
  {
    var monitor = await CreateMonitor();
    var checkedAt = DateTimeOffset.UtcNow;

    var request = new RecordCheckResultRequest(
        Success: true,
        StatusCode: 200,
        ResponseTimeMs: 100,
        ErrorType: null,
        ErrorMessage: null,
        CheckedAt: checkedAt
    );

    var checkResponse = await _client.PostAsJsonAsync(
        $"/api/v1/monitors/{monitor.Id}/checks", request);

    Assert.Equal(HttpStatusCode.Created, checkResponse.StatusCode);

    var monitorResponse = await _client.GetAsync(
        $"/api/v1/monitors/{monitor.Id}");

    var updatedMonitor = await monitorResponse.Content
        .ReadFromJsonAsync<MonitoredEndpoint>();

    Assert.NotNull(updatedMonitor);
    Assert.Equal("up", updatedMonitor.Status);
    Assert.Equal(1, updatedMonitor.ConsecutiveSuccesses);
    Assert.Equal(0, updatedMonitor.ConsecutiveFailures);
    Assert.NotNull(updatedMonitor.LastCheckedAt);
  }

  [Fact]
  public async Task GetCheckResults_ReturnsNewestFirst()
  {
    var monitor = await CreateMonitor();
    var firstCheckTime = DateTimeOffset.UtcNow.AddMinutes(-1);
    var secondCheckTime = DateTimeOffset.UtcNow;

    await RecordCheck(
        monitor.Id,
        success: true,
        firstCheckTime
    );

    await RecordCheck(
        monitor.Id,
        success: false,
        secondCheckTime
    );

    var response = await _client.GetAsync(
        $"/api/v1/monitors/{monitor.Id}/checks?limit=20");

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var results =
        await response.Content
        .ReadFromJsonAsync<List<CheckResultResponse>>();

    Assert.NotNull(results);
    Assert.Equal(2, results.Count);
    Assert.Equal(secondCheckTime, results[0].CheckedAt);
    Assert.Equal(firstCheckTime, results[1].CheckedAt);
  }

  [Fact]
  public async Task RecordCheckForMissingMonitor_ReturnsNotFound()
  {
    var request = new RecordCheckResultRequest(
        Success: true,
        StatusCode: 200,
        ResponseTimeMs: 100,
        ErrorType: null,
        ErrorMessage: null,
        CheckedAt: DateTimeOffset.UtcNow);

    var response = await _client.PostAsJsonAsync(
        $"/api/v1/monitors/{Guid.NewGuid()}/checks",
        request);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task NegativeResponseTime_ReturnsBadRequest()
  {
    var monitor = await CreateMonitor();

    var request = new RecordCheckResultRequest(
        Success: false,
        StatusCode: null,
        ResponseTimeMs: -1,
        ErrorType: "timeout",
        ErrorMessage: "Request timed out",
        CheckedAt: DateTimeOffset.UtcNow
    );

    var response = await _client.PostAsJsonAsync($"/api/v1/monitors/{monitor.Id}/checks", request);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  private async Task<MonitoredEndpoint> CreateMonitor()
  {
    var request = new CreateMonitorRequest(
        Name: $"Check Test API {Guid.NewGuid()}",
        Url: "https://example.com/health",
        IntervalSeconds: 60,
        TimeoutSeconds: 5,
        ExpectedStatusCode: 200
    );

    var response = await _client.PostAsJsonAsync("/api/v1/monitors", request);

    response.EnsureSuccessStatusCode();

    var monitor = await response.Content.ReadFromJsonAsync<MonitoredEndpoint>();

    return monitor ?? throw new InvalidOperationException("Monitor response was empty.");
  }

  private async Task RecordCheck(
      Guid monitorId,
      bool success,
      DateTimeOffset checkedAt)
  {
    var request = new RecordCheckResultRequest(
        Success: success,
        StatusCode: success ? 200 : 500,
        ResponseTimeMs: 100,
        ErrorType:
            success ? null : "unexpected_status",
        ErrorMessage:
            success ? null : "Received HTTP 500",
        CheckedAt: checkedAt);

    var response = await _client.PostAsJsonAsync(
        $"/api/v1/monitors/{monitorId}/checks",
        request);

    response.EnsureSuccessStatusCode();
  }
}
