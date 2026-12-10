FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY UptimeMonitor.slnx ./
COPY dotnet-tools.json ./

COPY services/checker-worker/UptimeMonitor.Checker/UptimeMonitor.Checker.csproj \
    services/checker-worker/UptimeMonitor.Checker/

RUN dotnet restore \
    services/checker-worker/UptimeMonitor.Checker/UptimeMonitor.Checker.csproj

COPY services/checker-worker/UptimeMonitor.Checker/ \
    services/checker-worker/UptimeMonitor.Checker/

RUN dotnet publish \
    services/checker-worker/UptimeMonitor.Checker/UptimeMonitor.Checker.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish ./

ENV DOTNET_ENVIRONMENT=Production

USER app

ENTRYPOINT ["dotnet", "UptimeMonitor.Checker.dll"]