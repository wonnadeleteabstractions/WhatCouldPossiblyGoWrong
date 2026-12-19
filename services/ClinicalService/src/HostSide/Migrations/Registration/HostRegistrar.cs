using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Registration;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.Migrations.Registration;

/// <summary>
///     Registers migration host services.
/// </summary>
public static class HostRegistrar
{
    private const string ConnectionStringName = ClinicalDbContextSettings.ConnectingStringName;

    /// <summary>
    ///     Adds the DbContext and the migration executor.
    /// </summary>
    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly().FullName;

        services
            .AddDbContext<ClinicalDbContext>(options =>
            {
                options.UseNpgsql(
                    GetConnectionString(configuration),
                    optionsBuilder =>
                    {
                        optionsBuilder.MigrationsAssembly(assembly);
                    });
            })
            .AddMigrationExecutor<ClinicalDbContext>()
            .AddSingleton<MigrationStartup>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
             ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not found.");
    }
}