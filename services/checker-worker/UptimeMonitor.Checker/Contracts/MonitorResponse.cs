namespace UptimeMonitor.Checker.Contracts;

public sealed record MonitorResponse(
    Guid Id,
    String Name,
    string Url,
    int IntervalSeconds,
    int TimeoutSeconds,
    int ExpectedStatusCode,
    bool Enabled,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastCheckedAt
);
