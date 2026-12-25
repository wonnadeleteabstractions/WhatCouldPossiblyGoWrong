using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Configures <see cref="BlobDbContext"/> with custom settings.
/// </summary>
public sealed class BlobDbContextConfigurator(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    BlobDbContextSettings blobOverrides)
    : DbContextConfiguratorBase<BlobDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextSettings ConfigureSettings(DbContextSettings settings)
    {
        blobOverrides.Apply(settings);
        return settings;
    }
}