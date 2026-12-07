using System.Net.Http.Json;
using UptimeMonitor.Checker.Contracts;
using UptimeMonitor.Checker.Models;

namespace UptimeMonitor.Checker.Services;

public sealed class MonitorApiClient(
    HttpClient httpClient,
    ILogger<MonitorApiClient> logger)
{
    public async Task<IReadOnlyList<MonitorResponse>> GetMonitorsAsync(
        CancellationToken cancellationToken)
    {
        var monitors =
            await httpClient.GetFromJsonAsync<List<MonitorResponse>>(
                "/api/v1/monitors",
                cancellationToken);

        return monitors ?? [];
    }

    public async Task RecordCheckResultAsync(
        Guid monitorId,
        EndpointCheckResult result,
        CancellationToken cancellationToken)
    {
        var request = new RecordCheckResultRequest(
            Success: result.Success,
            StatusCode: result.StatusCode,
            ResponseTimeMs: result.ResponseTimeMs,
            ErrorType: result.ErrorType,
            ErrorMessage: result.ErrorMessage,
            CheckedAt: result.CheckedAt);

        using var response =
            await httpClient.PostAsJsonAsync(
                $"/api/v1/monitors/{monitorId}/checks",
                request,
                cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            logger.LogError(
                "Failed to record result for monitor {MonitorId}. "
                + "API returned {StatusCode}: {ResponseBody}",
                monitorId,
                (int)response.StatusCode,
                responseBody);

            response.EnsureSuccessStatusCode();
        }
    }
}