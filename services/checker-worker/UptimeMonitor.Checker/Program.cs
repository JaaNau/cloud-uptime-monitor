using System.ComponentModel;
using UptimeMonitor.Checker;
using UptimeMonitor.Checker.Options;
using UptimeMonitor.Checker.Services;


var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<CheckerOptions>()
    .Bind(
        builder.Configuration.GetSection(
            CheckerOptions.SectionName
        ))
        .Validate(
            options =>
                options.PollingIntervalSeconds > 0,
            "Polling interval must be greater than zero.")
        .Validate(
            options =>
                options.MaximumConcurrentChecks > 0,
            "Maximum concurrent checks must be greater than zero.")
        .ValidateOnStart();
builder.Services.AddHttpClient<MonitorApiClient>(
    client =>
    {
      var apiUrl =
          builder.Configuration["MonitorApi:BaseUrl"]
          ?? throw new InvalidOperationException(
              "MonitorApi:BaseUrl is missing."
          );

      client.BaseAddress = new Uri(apiUrl);
      client.Timeout = TimeSpan.FromSeconds(30);
    }
);

builder.Services.AddHttpClient(
    "monitored-endpoints",
    ClientCertificateOption =>
    {
      ClientCertificateOption.DefaultRequestHeaders.UserAgent.ParseAdd(
          "CloudUptimeMonitor/1.0"
      );
    }
);

builder.Services.AddSingleton<EndpointChecker>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
