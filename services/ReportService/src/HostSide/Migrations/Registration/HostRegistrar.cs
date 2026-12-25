using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Registration;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.Migrations.Registration;

/// <summary>
///     Registers migration host services.
/// </summary>
public static class HostRegistrar
{
    private const string ConnectionStringName = ReportDbContextSettings.ConnectingStringName;

    /// <summary>
    ///     Adds the DbContext and the migration executor.
    /// </summary>
    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly().FullName;

        services
            .AddDbContext<ReportDbContext>(options =>
            {
                options.UseNpgsql(
                    GetConnectionString(configuration),
                    optionsBuilder =>
                    {
                        optionsBuilder.MigrationsAssembly(assembly);
                    });
            })
            .AddMigrationExecutor<ReportDbContext>()
            .AddSingleton<MigrationStartup>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
             ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not found.");
    }
}