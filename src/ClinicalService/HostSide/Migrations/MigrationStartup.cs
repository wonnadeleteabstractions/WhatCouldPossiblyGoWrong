using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.Migrations;

/// <summary>
///     Applies pending ClinicalService database migrations.
/// </summary>
public sealed class MigrationStartup(
    IDbMigrationManager migrationManager,
    ILoggerFactory loggerFactory)
{
    /// <summary>
    ///     Applies all pending migrations.
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger<MigrationStartup>();
        await migrationManager.ApplyMigrationsAsync(logger, cancellationToken);
    }
}