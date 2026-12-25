using System.Reflection;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Authentication;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.ReportService.Providers;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Caching;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Postgres;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Redis;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Registration;

/// <summary>
///     Registers host services.
/// </summary>
public static class HostRegistrar
{
    private const string PostgresConnectionStringName = ReportDbContextSettings.ConnectingStringName;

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
                        }));
            })
            .AddHttpContextAccessor()
            .AddScoped<IAccessTokenAccessor, HttpContextAccessTokenAccessor>()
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
}