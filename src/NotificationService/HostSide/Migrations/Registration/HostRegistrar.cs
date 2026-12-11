using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Registration;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations.Registration;

public static class HostRegistrar
{
    private const string ConnectionStringName = NotificationDbContextSettings.ConnectingStringName;

    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly().FullName;

        services
            .AddDbContext<NotificationDbContext>(options =>
            {
                options.UseNpgsql(
                    GetConnectionString(configuration),
                    optionsBuilder =>
                    {
                        optionsBuilder.MigrationsAssembly(assembly);
                    });
            })
            .AddMigrationExecutor<NotificationDbContext>()
            .AddSingleton<MigrationStartup>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
             ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not found.");
    }
}