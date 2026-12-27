# syntax=docker/dockerfile:1

# Build from the repository root (Shared packages come from GitHub Packages):
#   docker build -f services/NotificationService/src/HostSide/Migrations/Dockerfile \
#     --secret id=github_username,env=GITHUB_USERNAME \
#     --secret id=github_token,env=GITHUB_TOKEN \
#     -t wcpgw/notification-migrations:local .
# The "base" stage is also what the Visual Studio "Docker" launch profile runs in fast mode.

ARG DOTNET_VERSION=11.0

FROM mcr.microsoft.com/dotnet/runtime:${DOTNET_VERSION} AS base
WORKDIR /app
ENV DOTNET_ENVIRONMENT=Docker
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY version.txt ./
# Whole services tree: hosts reference Contracts projects of other services.
COPY services/ services/

# Restore and publish in one step: the restored packages live only in the cache mount.
# One cache per image (locked), so parallel builds never unpack the same package into one folder.
RUN --mount=type=secret,id=github_username,env=GITHUB_USERNAME \
    --mount=type=secret,id=github_token,env=GITHUB_TOKEN \
    --mount=type=cache,id=nuget-notification-migrations,target=/root/.nuget/packages,sharing=locked \
    dotnet restore services/NotificationService/src/HostSide/Migrations/WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations.csproj \
    && dotnet publish services/NotificationService/src/HostSide/Migrations/WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations.csproj \
       -c $BUILD_CONFIGURATION --no-restore -o /app/publish -p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations.dll"]
