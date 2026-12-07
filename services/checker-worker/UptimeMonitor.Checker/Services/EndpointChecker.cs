using System.Diagnostics;
using UptimeMonitor.Checker.Contracts;
using UptimeMonitor.Checker.Models;

namespace UptimeMonitor.Checker.Services;

public sealed class EndpointChecker(
    IHttpClientFactory httpClientFactory,
    ILogger<EndpointChecker> logger)
{
    public async Task<EndpointCheckResult> CheckAsync(
        MonitorResponse monitor,
        CancellationToken cancellationToken)
    {
        var checkedAt = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        using var timeoutSource =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        timeoutSource.CancelAfter(
            TimeSpan.FromSeconds(monitor.TimeoutSeconds));

        try
        {
            var client = httpClientFactory.CreateClient(
                "monitored-endpoints");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                monitor.Url);

            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                timeoutSource.Token);

            stopwatch.Stop();

            var statusCode = (int)response.StatusCode;
            var success =
                statusCode == monitor.ExpectedStatusCode;

            return new EndpointCheckResult(
                Success: success,
                StatusCode: statusCode,
                ResponseTimeMs: stopwatch.ElapsedMilliseconds,
                ErrorType:
                    success ? null : "unexpected_status",
                ErrorMessage:
                    success
                        ? null
                        : $"Expected HTTP "
                          + $"{monitor.ExpectedStatusCode} "
                          + $"but received HTTP {statusCode}.",
                CheckedAt: checkedAt);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();

            logger.LogWarning(
                "Monitor {MonitorId} timed out after {TimeoutSeconds} seconds",
                monitor.Id,
                monitor.TimeoutSeconds);

            return new EndpointCheckResult(
                Success: false,
                StatusCode: null,
                ResponseTimeMs: stopwatch.ElapsedMilliseconds,
                ErrorType: "timeout",
                ErrorMessage:
                    $"Request timed out after "
                    + $"{monitor.TimeoutSeconds} seconds.",
                CheckedAt: checkedAt);
        }
        catch (HttpRequestException exception)
        {
            stopwatch.Stop();

            logger.LogWarning(
                exception,
                "HTTP request failed for monitor {MonitorId}",
                monitor.Id);

            return new EndpointCheckResult(
                Success: false,
                StatusCode: null,
                ResponseTimeMs: stopwatch.ElapsedMilliseconds,
                ErrorType: "http_request_error",
                ErrorMessage: exception.Message,
                CheckedAt: checkedAt);
        }
    }
}