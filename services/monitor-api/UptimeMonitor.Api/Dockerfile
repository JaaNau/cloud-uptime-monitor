FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY UptimeMonitor.slnx ./
COPY dotnet-tools.json ./

COPY services/monitor-api/UptimeMonitor.Api/UptimeMonitor.Api.csproj \
    services/monitor-api/UptimeMonitor.Api/

RUN dotnet restore \
    services/monitor-api/UptimeMonitor.Api/UptimeMonitor.Api.csproj

COPY services/monitor-api/UptimeMonitor.Api/ \
    services/monitor-api/UptimeMonitor.Api/

RUN dotnet publish \
    services/monitor-api/UptimeMonitor.Api/UptimeMonitor.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

USER root

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "UptimeMonitor.Api.dll"]