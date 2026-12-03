namespace UptimeMonitor.Api.Contracts;

public sealed record CheckResultResponse(
    Guid Id,
    Guid MonitorId,
    bool Success,
    int? StatusCode,
    long ResponseTimeMs,
    string? ErrorType,
    string? ErrorMessage,
    DateTimeOffset CheckedAt);
