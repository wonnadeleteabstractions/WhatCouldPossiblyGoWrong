using System.Reflection;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.IdentityService.Providers;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Caching;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.ExternalApi;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Postgres;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Redis;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Registration;

/// <summary>
///     Registers host services.
/// </summary>
public static class HostRegistrar
{
    private const string PostgresConnectionStringName = IdentityDbContextSettings.ConnectingStringName;
    private const string KeycloakHealthCheckName = "keycloak";

    /// <summary>
    ///     Adds all services required by the WebApi host.
    /// </summary>
    public static IServiceCollection AddWebApiHost(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IHostBuilder host)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var (redisConnectionString, redisPassword) = GetRedisOptions(configuration);

        services
            .AddEndpointsApiExplorer()
            .AddWebModules(configuration, environment, host, options =>
            {
                options
                    .FromAssemblies(assembly)
                    .UseCaching()
                    .UseLogging()
                    .UseExceptionHandling()
                    .UseCors()
                    .UseTrafficControl()
                    .UseUserSessions()
                    .UseSwagger()
                    .UseHealthChecks(health => health
                        .UsePostgres(new PostgresHealthCheckOptions
                        {
                            ConnectionString = GetPostgresConnectionString(configuration)
                        })
                        .UseRedis(new RedisHealthCheckOptions
                        {
                            ConnectionString = redisConnectionString,
                            Password = redisPassword
                        })
                        .UseApi(new ExternalApiHealthCheckOptions
                        {
                            Name = KeycloakHealthCheckName,
                            Url = GetKeycloakDiscoveryUrl(configuration)
                        }));
            })
            .AddAllLayers(configuration)
            .AddEndpoints(assembly);

        return services;
    }

    private static string GetPostgresConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(PostgresConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{PostgresConnectionStringName}' was not found.");
    }

    private static (string ConnectionString, string Password) GetRedisOptions(IConfiguration configuration)
    {
        var options = configuration
            .GetSection(CachingOptions.SectionName)
            .Get<CachingOptions>()
            ?? throw new InvalidOperationException(
                $"Missing required configuration section '{CachingOptions.SectionName}'.");

        return (options.ConnectionString, options.Password);
    }

    private static Uri GetKeycloakDiscoveryUrl(IConfiguration configuration)
    {
        var options = configuration
            .GetSection(KeycloakOptions.SectionName)
            .Get<KeycloakOptions>()
            ?? throw new InvalidOperationException(
                $"Missing required configuration section '{KeycloakOptions.SectionName}'.");

        return new Uri($"{options.AuthServerUrl.TrimEnd('/')}/realms/{options.Realm}/.well-known/openid-configuration");
    }
}
