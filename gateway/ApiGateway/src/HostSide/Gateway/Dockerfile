# syntax=docker/dockerfile:1

# Build from the repository root (Shared packages come from GitHub Packages):
#   docker build -f gateway/ApiGateway/src/HostSide/Gateway/Dockerfile \
#     --secret id=github_username,env=GITHUB_USERNAME \
#     --secret id=github_token,env=GITHUB_TOKEN \
#     -t wcpgw/api-gateway:local .
# The "base" stage is also what the Visual Studio "Docker" launch profile runs in fast mode.

ARG DOTNET_VERSION=11.0

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS base
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8080
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY version.txt ./
# The gateway imports the build props and central package versions of services/.
COPY services/Directory.Build.props services/Directory.Build.targets services/Directory.Packages.props services/roslynator.config services/
COPY gateway/ApiGateway/ gateway/ApiGateway/

# Restore and publish in one step: the restored packages live only in the cache mount.
# One cache per image (locked), so parallel builds never unpack the same package into one folder.
RUN --mount=type=secret,id=github_username,env=GITHUB_USERNAME \
    --mount=type=secret,id=github_token,env=GITHUB_TOKEN \
    --mount=type=cache,id=nuget-api-gateway,target=/root/.nuget/packages,sharing=locked \
    dotnet restore gateway/ApiGateway/src/HostSide/Gateway/WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.csproj \
    && dotnet publish gateway/ApiGateway/src/HostSide/Gateway/WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.csproj \
       -c $BUILD_CONFIGURATION --no-restore -o /app/publish -p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.dll"]
