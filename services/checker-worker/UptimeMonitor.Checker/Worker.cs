using System.Linq.Expressions;
using Microsoft.Extensions.Options;
using UptimeMonitor.Checker.Contracts;
using UptimeMonitor.Checker.Options;
using UptimeMonitor.Checker.Services;

namespace UptimeMonitor.Checker;

public class Worker(
    MonitorApiClient monitorApiClient,
    EndpointChecker endpointChecker,
    IOptions<CheckerOptions> options,
    ILogger<Worker> logger) 
    : BackgroundService
{
    private readonly CheckerOptions _options = 
        options.Value;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Checker Worker started"
        );

        using var timer = new PeriodicTimer(
            TimeSpan.FromSeconds(
                _options.PollingIntervalSeconds
            )
        );

        await RunCheckCycle(stoppingToken);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunCheckCycle(stoppingToken);
        }
    }

    private async Task RunCheckCycle(
        CancellationToken cancellationToken
    )
    {
        try
        {
            var monitors =
                await monitorApiClient.GetMonitorAsync(
                    cancellationToken
                );

                var dueMonitors = monitors.Where(isDue).ToArray();

                logger.LogInformation(
                    "Found {DueMonitorCount} monitors due for checking",
                    dueMonitors.Length
                );

                foreach (var monitor in dueMonitors)
            {
                await CheckMonitor(
                    monitor,
                    cancellationToken
                );
            }
            
        }
        catch (OperationCanceledException)
            when(cancellationToken.IsCancellationRequested){
                // Normal service shutdown.
            }
            catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Chcker cycle failed"
            );
        }
    }
    private static bool IsDue(
        MonitorResponse monitor
    )
    {
        if (!monitor.Enabled)
        {
            return false;
        }

        if (monitor.LastCheckedat is null)
        {
            return true;
        }

        var nextCheckAt =
            monitor.LastCheckedat.Value.AddSeconds(
                monitor.IntervalSeconds
            );
        
        return nextCheckAt <= DateTimeOffset.UtcNow;
    }

    private async Task CheckMonitor(
        MonitorResponse monitor,
        CancellationToken cancellationToken
    )
    {
        logger.LogInformation(
            "Checking monitor {MonitorId}: {MonitorName}",
            monitor.Id,
            monitor.Name
        );

        var result = await endpointChecker.CheckAsync(
            monitor,
            cancellationToken
        );

        await monitorApiClient.RecordCheckResultAsync(
            monitor.Id,
            result,
            cancellationToken
        );

        logger.LogInformation(
            "Monitor {MonitorId} completed with success={Success}, "
            + "statusCode={StatusCode}, responseTimeMs={ResponseTimeMs}",
            monitor.Id,
            result.Success,
            result.StatusCode,
            result.ResponseTimeMs
        );
    }
}
