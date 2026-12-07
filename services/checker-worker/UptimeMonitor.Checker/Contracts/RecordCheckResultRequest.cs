namespace UptimeMonitor.Checker.Contracts;

public sealed record RecordCheckResultRequest(
    bool Success,
    int? StatusCode,
    long ResponseTimeMs,
    string? ErrorType,
    string? ErrorMessage,
    DateTimeOffset CheckedAt
);
