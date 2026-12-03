using Microsoft.EntityFrameworkCore;
using UptimeMonitor.Api.Contracts;
using UptimeMonitor.Api.Data;
using UptimeMonitor.Api.Models;
using UptimeMonitor.Api.Services;

namespace UptimeMonitor.Api.Endpoints;

public static class CheckResultEndpoints
{
  public static IEndpointRouteBuilder MapCheckResultEndpoints(this IEndpointRouteBuilder endpoints)
  {
    var group = endpoints.MapGroup("/api/v1/monitors/{monitorId:guid}/checks")
    .WithTags("Check results");

    group.MapGet("/", GetCheckResults);
    group.MapPost("/", RecordCheckResult);

    return endpoints;
  }

  private static async Task<IResult> GetCheckResults(
      Guid monitorId,
      int? limit,
      MonitorDbContext database,
      CancellationToken cancellationToken
  )
  {
    var monitorExists = await database.Monitors.AnyAsync(
        monitor => monitor.Id == monitorId, cancellationToken
    );

    if (!monitorExists)
    {
      return Results.NotFound();
    }

    var requestedLimit = Math.Clamp(
        limit ?? 20,
        min: 1,
        max: 100
    );

    var results = await database.CheckResults
        .AsNoTracking()
        .Where(result => result.MonitorId == monitorId)
        .OrderByDescending(result => result.CheckedAt)
        .Take(requestedLimit)
        .Select(result => new CheckResultResponse(
                result.Id,
                result.MonitorId,
                result.Success,
                result.StatusCode,
                result.ResponseTimeMs,
                result.ErrorType,
                result.ErrorMessage,
                result.CheckedAt))
        .ToListAsync(cancellationToken);

    return Results.Ok(results);
  }

  private static async Task<IResult> RecordCheckResult(
      Guid monitorId,
      RecordCheckResultRequest request,
      MonitorDbContext database,
      CancellationToken cancellationToken
  )
  {
    var monitor = await database.Monitors.SingleOrDefaultAsync(
        monitor => monitor.Id == monitorId, cancellationToken
    );

    if (monitor is null)
    {
      return Results.NotFound();
    }

    var validationErrors = ValidateRequest(request);

    if (validationErrors.Count > 0)
    {
      return Results.ValidationProblem(validationErrors);
    }

    var checkResult = new CheckResult
    {
      Id = Guid.NewGuid(),
      MonitorId = monitorId,
      Monitor = monitor,
      Success = request.Success,
      StatusCode = request.StatusCode,
      ResponseTimeMs = request.ResponseTimeMs,
      ErrorType = request.ErrorType?.Trim(),
      ErrorMessage = request.ErrorMessage?.Trim(),
      CheckedAt = request.CheckedAt
    };

    MonitorStatusService.ApplyCheckResult(monitor, request.Success);

    monitor.LastCheckedAt = request.CheckedAt;

    await database.CheckResults.AddAsync(
        checkResult,
        cancellationToken
    );

    await database.SaveChangesAsync(
        cancellationToken
    );

    var response = ToResponse(checkResult);

    return Results.Created(
      $"/api/v1/monitors/{monitorId}/checks/{checkResult.Id}",
      response);
  }

  private static CheckResultResponse ToResponse(
        CheckResult result)
  {
    return new CheckResultResponse(
        Id: result.Id,
        MonitorId: result.MonitorId,
        Success: result.Success,
        StatusCode: result.StatusCode,
        ResponseTimeMs: result.ResponseTimeMs,
        ErrorType: result.ErrorType,
        ErrorMessage: result.ErrorMessage,
        CheckedAt: result.CheckedAt);
  }

  private static Dictionary<string, string[]> ValidateRequest(
      RecordCheckResultRequest request
  )
  {
    var errors = new Dictionary<string, string[]>();

    if (request.ResponseTimeMs < 0)
    {
      errors["responseTimeMs"] = ["Response time must not be negative."];
    }

    if (request.StatusCode is < 100 or > 599)
    {
      errors["statusCode"] = ["Status code must be between 100 and 599."];
    }

    if (request.Success && request.StatusCode is null)
    {
      errors["statusCode"] = ["A successful check must include a status code."];
    }

    if (request.CheckedAt == default)
    {
      errors["checkedAt"] = ["Check time is required."];
    }

    if (request.ErrorType?.Length > 100)
    {
      errors["errorType"] = ["Error type must not exceed 100 characters"];
    }

    if (request.ErrorMessage?.Length > 1000)
    {
      errors["errorMessage"] = ["Error message must not exceed 1000 characters."];
    }

    return errors;
  }
}
