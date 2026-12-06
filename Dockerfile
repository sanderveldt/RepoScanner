FROM ghcr.io/gitleaks/gitleaks:v8.30.1 AS gitleaks

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/RepoScanner.Core/RepoScanner.Core.csproj src/RepoScanner.Core/
COPY src/RepoScanner.Scanners/RepoScanner.Scanners.csproj src/RepoScanner.Scanners/
COPY src/RepoScanner.Mcp/RepoScanner.Mcp.csproj src/RepoScanner.Mcp/
RUN dotnet restore src/RepoScanner.Mcp/RepoScanner.Mcp.csproj

COPY src/ src/
RUN dotnet publish src/RepoScanner.Mcp/RepoScanner.Mcp.csproj \
    -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0
RUN apt-get update \
    && apt-get install -y --no-install-recommends git ca-certificates \
    && rm -rf /var/lib/apt/lists/* \
    && git config --system --add safe.directory '*'

COPY --from=gitleaks /usr/bin/gitleaks /usr/local/bin/gitleaks
COPY --from=build /app/publish /app

WORKDIR /app
USER $APP_UID
ENTRYPOINT ["dotnet", "RepoScanner.Mcp.dll"]
