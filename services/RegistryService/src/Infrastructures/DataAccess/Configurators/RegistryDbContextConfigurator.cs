using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="RegistryDbContext"/> with custom settings.
/// </summary>
public sealed class RegistryDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    RegistryDbContextSettings registryOverrides)
    : DbContextConfiguratorBase<RegistryDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        registryOverrides.Apply(settings);
        return settings;
    }
}