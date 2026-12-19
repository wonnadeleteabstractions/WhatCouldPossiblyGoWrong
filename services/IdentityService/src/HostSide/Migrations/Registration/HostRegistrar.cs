using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Migrations.Registration;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.Migrations.Registration;

public static class HostRegistrar
{
    private const string ConnectionStringName = IdentityDbContextSettings.ConnectingStringName;

    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly().FullName;

        services
            .AddDbContext<IdentityDbContext>(options =>
            {
                options.UseNpgsql(
                    GetConnectionString(configuration),
                    optionsBuilder =>
                    {
                        optionsBuilder.MigrationsAssembly(assembly);
                    });
            })
            .AddMigrationExecutor<IdentityDbContext>()
            .AddSingleton<MigrationStartup>();

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
             ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not found.");
    }
}