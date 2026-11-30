using UptimeMonitor.Api.Models;

namespace UptimeMonitor.Api.Services;

public static class MonitorStatusService
{
    private const int FailuresRequiredForDown = 3;
    private const int SuccessesRequiredForRecovery = 2;

    public static void ApplyCheckResult(
        MonitoredEndpoint monitor,
        bool success
    )
    {
        if (success)
        {
            ApplySuccessfulCheck(monitor);
            return;
        }

        ApplyFailedCheck(monitor);
    }
    private static void ApplySuccessfulCheck(
        MonitoredEndpoint monitor
    )
    {
        monitor.ConsecutiveSuccesses++;
        monitor.ConsecutiveFailures = 0;

        if (monitor.Status == "down" && monitor.ConsecutiveSuccesses < SuccessesRequiredForRecovery)
        {
            return;
        }

        monitor.Status = "up";
    }

    private static void ApplyFailedCheck(
        MonitoredEndpoint monitor
    )
    {
        monitor.ConsecutiveFailures++;
        monitor.ConsecutiveSuccesses = 0;

        monitor.Status = monitor.ConsecutiveFailures >= FailuresRequiredForDown ? "down" : "degraded";
    }
}