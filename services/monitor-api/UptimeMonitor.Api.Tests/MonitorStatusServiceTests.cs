using UptimeMonitor.Api.Contracts;
using UptimeMonitor.Api.Models;
using UptimeMonitor.Api.Services;

namespace UptimeMonitor.Api.Tests;

public sealed class MonitorStatusServiceTests
{
    [Fact]
    public void SuccessfulCheck_SetsPendingMonitorToUp()
    {
        var monitor = CreateMonitor();

        MonitorStatusService.ApplyCheckResult(monitor, success: true);

        Assert.Equal("up", monitor.Status);
        Assert.Equal(1, monitor.ConsecutiveSuccesses);
        Assert.Equal(0, monitor.ConsecutiveFailures);
    }

    [Fact]
    public void FirstFailedCheck_SetsMonitorToDegraded()
    {
        var monitor = CreateMonitor();
        MonitorStatusService.ApplyCheckResult(monitor, success: false);

        Assert.Equal("degraded", monitor.Status);
        Assert.Equal(0, monitor.ConsecutiveSuccesses);
        Assert.Equal(1, monitor.ConsecutiveFailures);
    }
    [Fact]
    public void ThirdCOnsecutiveFailedCheck_SetsMonitorToDown()
    {
        var monitor = CreateMonitor();

        MonitorStatusService.ApplyCheckResult(monitor, success: false);
        MonitorStatusService.ApplyCheckResult(monitor, success: false);
        MonitorStatusService.ApplyCheckResult(monitor, success: false);

        Assert.Equal("down", monitor.Status);
        Assert.Equal(0, monitor.ConsecutiveSuccesses);
        Assert.Equal(3, monitor.ConsecutiveFailures);
    }

    [Fact]
    public void OneSuccessfulCheck_DoesNotRecoverDownMonitor()
    {
        var monitor = CreateMonitor();
        monitor.Status = "down";
        monitor.ConsecutiveFailures = 3;

        MonitorStatusService.ApplyCheckResult(monitor, success: true);

        Assert.Equal("down", monitor.Status);
        Assert.Equal(1, monitor.ConsecutiveSuccesses);
        Assert.Equal(0, monitor.ConsecutiveFailures);
    }

    [Fact]
    public void TwoSuccessfulChecks_RecoverDownMonitor()
    {
        var monitor = CreateMonitor();
        monitor.Status = "down";
        monitor.ConsecutiveFailures = 3;

        MonitorStatusService.ApplyCheckResult(monitor, success: true);
        MonitorStatusService.ApplyCheckResult(monitor, success: true);

        Assert.Equal("up", monitor.Status);
        Assert.Equal(2, monitor.ConsecutiveSuccesses);
        Assert.Equal(0, monitor.ConsecutiveFailures);
    }

    [Fact]
    public void FailedCheck_ResetsSuccessCounter()
    {
        var monitor = CreateMonitor();
        monitor.Status = "up";
        monitor.ConsecutiveSuccesses = 5;

        MonitorStatusService.ApplyCheckResult(monitor, success: true);
        
        Assert.Equal("degraded", monitor.Status);
        Assert.Equal(0, monitor.ConsecutiveSuccesses);
        Assert.Equal(1, monitor.ConsecutiveFailures);
    }


    private static MonitoredEndpoint CreateMonitor()
    {
        return new MonitoredEndpoint
        {
            Id = Guid.NewGuid(),
            Name = "Test API",
            Url = "https://example.com/health",
            IntervalSeconds = 60,
            TimeoutSeconds = 5,
            ExpectedStatusCode = 200,
            Enabled = true,
            Status = "pending",
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}