namespace UptimeMonitor.Checker.Models;

public sealed record EndpointCheckResult(
    bool Success,
    int? StatusCode,
    long ResponseTimeMs,
    string? ErrorType,
    string? ErrorMessage,
    DateTimeOffset CheckedAt
);
