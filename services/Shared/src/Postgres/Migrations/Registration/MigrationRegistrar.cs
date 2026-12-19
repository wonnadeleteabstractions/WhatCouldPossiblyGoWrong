using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Abstractions;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Registration;

/// <summary>
///     Registers migration manager.
/// </summary>
public static class MigrationRegistrar
{
    /// <summary>
    ///     Adds migration manager.
    /// </summary>
    public static IServiceCollection AddMigrationExecutor<TDbContext>(
       this IServiceCollection services)
       where TDbContext : DbContext
    {
        services.AddSingleton<IDbMigrationManager, DbMigrationManager<TDbContext>>();
        return services;
    }
}