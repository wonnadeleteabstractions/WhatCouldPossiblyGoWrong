using System.Reflection;
using WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.Consumers;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.IdentityService.Providers;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Postgres;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.Registration;

/// <summary>
///     Registers host services.
/// </summary>
public static class HostRegistrar
{
    private const string PostgresConnectionStringName = IdentityDbContextSettings.ConnectingStringName;

    /// <summary>
    ///     Adds all services required by the Consumers host: RabbitMQ consumers, without HTTP endpoints.
    /// </summary>
    public static IServiceCollection AddConsumersHost(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IHostBuilder host)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services
            .AddWebModules(configuration, environment, host, options =>
            {
                options
                    .FromAssemblies(assembly)
                    .UseLogging()
                    .UseUserSessions()
                    .UseHealthChecks(health => health
                        .UsePostgres(new PostgresHealthCheckOptions
                        {
                            ConnectionString = GetPostgresConnectionString(configuration)
                        }));
            })
            .AddAllLayers(configuration, AddConsumers);

        return services;
    }

    private static void AddConsumers(RabbitMqConsumerBuilder consumers)
    {
        consumers
            .AddConsumer<PractitionerRegisteredEvent, PractitionerRegisteredEventConsumer>()
            .AddConsumer<PractitionerActivatedEvent, PractitionerActivatedEventConsumer>()
            .AddConsumer<PractitionerDeactivatedEvent, PractitionerDeactivatedEventConsumer>();
    }

    private static string GetPostgresConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(PostgresConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{PostgresConnectionStringName}' was not found.");
    }
}