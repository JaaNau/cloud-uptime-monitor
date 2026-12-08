using UptimeMonitor.Checker.Contracts;
using UptimeMonitor.Checker.Services;

namespace UptimeMonitor.Checker.Tests;

public sealed class MonitorScheduleServiceTests
{
  private static readonly DateTimeOffset CurrentTime =
      new(
          2026,
          12,
          7,
          12,
          0,
          0,
          TimeSpan.Zero);

  [Fact]
  public void NewEnabledMonitor_IsDue()
  {
    var monitor = CreateMonitor(
        enabled: true,
        lastCheckedAt: null);

    var isDue = MonitorScheduleService.IsDue(
        monitor,
        CurrentTime);

    Assert.True(isDue);
  }

  [Fact]
  public void DisabledMonitor_IsNotDue()
  {
    var monitor = CreateMonitor(
        enabled: false,
        lastCheckedAt: null);

    var isDue = MonitorScheduleService.IsDue(
        monitor,
        CurrentTime);

    Assert.False(isDue);
  }

  [Fact]
  public void RecentlyCheckedMonitor_IsNotDue()
  {
    var monitor = CreateMonitor(
        enabled: true,
        lastCheckedAt:
            CurrentTime.AddSeconds(-30),
        intervalSeconds: 60);

    var isDue = MonitorScheduleService.IsDue(
        monitor,
        CurrentTime);

    Assert.False(isDue);
  }

  [Fact]
  public void MonitorAtExactNextCheckTime_IsDue()
  {
    var monitor = CreateMonitor(
        enabled: true,
        lastCheckedAt:
            CurrentTime.AddSeconds(-60),
        intervalSeconds: 60);

    var isDue = MonitorScheduleService.IsDue(
        monitor,
        CurrentTime);

    Assert.True(isDue);
  }

  [Fact]
  public void OverdueMonitor_IsDue()
  {
    var monitor = CreateMonitor(
        enabled: true,
        lastCheckedAt:
            CurrentTime.AddMinutes(-5),
        intervalSeconds: 60);

    var isDue = MonitorScheduleService.IsDue(
        monitor,
        CurrentTime);

    Assert.True(isDue);
  }

  private static MonitorResponse CreateMonitor(
      bool enabled,
      DateTimeOffset? lastCheckedAt,
      int intervalSeconds = 60)
  {
    return new MonitorResponse(
        Id: Guid.NewGuid(),
        Name: "Schedule Test API",
        Url: "https://example.com",
        IntervalSeconds: intervalSeconds,
        TimeoutSeconds: 5,
        ExpectedStatusCode: 200,
        Enabled: enabled,
        Status: "pending",
        CreatedAt: CurrentTime.AddHours(-1),
        LastCheckedAt: lastCheckedAt);
  }
}
