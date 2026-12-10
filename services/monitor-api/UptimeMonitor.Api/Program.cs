using Microsoft.EntityFrameworkCore;
using UptimeMonitor.Api.Data;
using UptimeMonitor.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var monitorDatabaseConnectionString =
    builder.Configuration.GetConnectionString(
        "MonitorDatabase");

builder.Services.AddDbContext<MonitorDbContext>(
    options =>
    {
      if (!string.IsNullOrWhiteSpace(
              monitorDatabaseConnectionString))
      {
        options.UseNpgsql(
            monitorDatabaseConnectionString);
      }
    });

var app = builder.Build();

if (!string.IsNullOrWhiteSpace(
        monitorDatabaseConnectionString))
{
  using var scope = app.Services.CreateScope();

  var database =
      scope.ServiceProvider
          .GetRequiredService<MonitorDbContext>();

  await database.Database.MigrateAsync();
}

app.UseExceptionHandler();

app.MapGet("/", () => Results.Ok(new
{
  service = "uptime-monitor-api",
  status = "running"
}));

app.MapHealthChecks("/health");
app.MapMonitorEndpoints();
app.MapCheckResultEndpoints();

app.Run();

public partial class Program;
