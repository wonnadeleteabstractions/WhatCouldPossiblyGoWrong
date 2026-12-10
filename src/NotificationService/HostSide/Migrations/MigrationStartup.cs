using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations;

public sealed class MigrationStartup(
    IDbMigrationManager migrationManager,
    ILoggerFactory loggerFactory)
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger<MigrationStartup>();
        await migrationManager.ApplyMigrationsAsync(logger, cancellationToken);
    }
}