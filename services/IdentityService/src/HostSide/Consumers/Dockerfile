# syntax=docker/dockerfile:1

# Build from the repository root (Shared packages come from GitHub Packages):
#   docker build -f services/IdentityService/src/HostSide/Consumers/Dockerfile \
#     --secret id=github_username,env=GITHUB_USERNAME \
#     --secret id=github_token,env=GITHUB_TOKEN \
#     -t wcpgw/identity-consumers:local .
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
# Whole services tree: hosts reference Contracts projects of other services.
COPY services/ services/

# Restore and publish in one step: the restored packages live only in the cache mount.
# One cache per image (locked), so parallel builds never unpack the same package into one folder.
RUN --mount=type=secret,id=github_username,env=GITHUB_USERNAME \
    --mount=type=secret,id=github_token,env=GITHUB_TOKEN \
    --mount=type=cache,id=nuget-identity-consumers,target=/root/.nuget/packages,sharing=locked \
    dotnet restore services/IdentityService/src/HostSide/Consumers/WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.csproj \
    && dotnet publish services/IdentityService/src/HostSide/Consumers/WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.csproj \
       -c $BUILD_CONFIGURATION --no-restore -o /app/publish -p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.dll"]
