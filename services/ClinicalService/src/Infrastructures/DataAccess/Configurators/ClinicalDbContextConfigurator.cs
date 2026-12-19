using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="ClinicalDbContext"/> with custom settings.
/// </summary>
public sealed class ClinicalDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    ClinicalDbContextSettings clinicalOverrides)
    : DbContextConfiguratorBase<ClinicalDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        clinicalOverrides.Apply(settings);
        return settings;
    }
}