using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="NotificationDbContext"/> with custom settings.
/// </summary>
public sealed class NotificationDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    NotificationDbContextSettings notificationOverrides)
    : DbContextConfiguratorBase<NotificationDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        notificationOverrides.Apply(settings);
        return settings;
    }
}