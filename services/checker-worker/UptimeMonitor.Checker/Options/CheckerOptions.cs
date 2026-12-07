namespace UptimeMonitor.Checker.Options;

public sealed class CheckerOptions
{
    public const string SectionName = "Checker";
    public int PollingIntervalSeconds { get; set; } = 5;
    public int MaximumConcurrentChecks { get; set; } = 5;
}