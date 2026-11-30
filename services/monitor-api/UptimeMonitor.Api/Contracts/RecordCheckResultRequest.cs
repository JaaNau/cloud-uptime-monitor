namespace UptimeMonitor.Api.Contracts;

public sealed record RecordCheckResultsRequest(
    bool Success,
    int? StatusCode,
    long ResponseTimeMs,
    string? ErrorType,
    string? ErrorMessage,
    DateTimeOffset CheckedAt
);