using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="IdentityDbContext"/> with custom settings.
/// </summary>
public sealed class IdentityDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    IdentityDbContextSettings identityOverrides)
    : DbContextConfiguratorBase<IdentityDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        identityOverrides.Apply(settings);
        return settings;
    }
}
