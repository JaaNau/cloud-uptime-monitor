using UptimeMonitor.Checker.Contracts;

namespace UptimeMonitor.Checker.Services;

public static class MonitorScheduleService
{
  public static bool IsDue(
      MonitorResponse monitor,
      DateTimeOffset currentTime
  )
  {
    if (!monitor.Enabled)
    {
      return false;
    }

    if (monitor.LastCheckedAt is null)
    {
      return true;
    }

    var nextCheckAt =
        monitor.LastCheckedAt.Value.AddSeconds(
            monitor.IntervalSeconds
        );

    return nextCheckAt <= currentTime;
  }
}
