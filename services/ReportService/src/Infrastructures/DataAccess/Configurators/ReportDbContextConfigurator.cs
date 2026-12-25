using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="ReportDbContext"/> with custom settings.
/// </summary>
public sealed class ReportDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    ReportDbContextSettings reportOverrides)
    : DbContextConfiguratorBase<ReportDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        reportOverrides.Apply(settings);
        return settings;
    }
}