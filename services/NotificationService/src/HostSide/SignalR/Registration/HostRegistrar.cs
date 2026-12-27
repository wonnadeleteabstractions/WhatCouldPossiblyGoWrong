using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.BackgroundJobs;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Reports;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.NotificationService.Providers;
using WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Caching;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Postgres;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Redis;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Registration;

/// <summary>
///     Registers host services.
/// </summary>
public static class HostRegistrar
{
    private const string PostgresConnectionStringName = NotificationDbContextSettings.ConnectingStringName;

    /// <summary>
    ///     Adds all services required by the SignalR host.
    /// </summary>
    public static IServiceCollection AddSignalRHost(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IHostBuilder host)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var (redisConnectionString, redisPassword) = GetRedisOptions(configuration);

        services
            .AddWebModules(configuration, environment, host, options =>
            {
                options
                    .FromAssemblies(assembly)
                    .UseLogging()
                    .UseExceptionHandling()
                    .UseUserSessions()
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
            .AddAllLayers(configuration, AddConsumers)
            .AddSignalR(configuration, environment)
            .Replace(ServiceDescriptor.Scoped<IRealtimeNotifier, SignalRRealtimeNotifier>())
            .AddBackgroundJobs()
            .AddHostedService<EmailDeliveryWorker>()
            .AddHostedService<NotificationCleanupWorker>();

        return services;
    }

    private static void AddConsumers(RabbitMqConsumerBuilder consumers)
    {
        consumers
            .AddConsumer<EmailConfirmationRequestedEvent, EmailConfirmationRequestedEventConsumer>()
            .AddConsumer<UserLoggedInEvent, UserLoggedInEventConsumer>()
            .AddConsumer<MedicalCardAccessGrantedEvent, MedicalCardAccessGrantedEventConsumer>()
            .AddConsumer<MedicalCardEmergencyAccessGrantedEvent, MedicalCardEmergencyAccessGrantedEventConsumer>()
            .AddConsumer<MedicalCardAccessRevokedEvent, MedicalCardAccessRevokedEventConsumer>()
            .AddConsumer<AllergyRecordedEvent, AllergyRecordedEventConsumer>()
            .AddConsumer<VaccinationRecordedEvent, VaccinationRecordedEventConsumer>()
            .AddConsumer<ReferralIssuedEvent, ReferralIssuedEventConsumer>()
            .AddConsumer<ReferralCancelledEvent, ReferralCancelledEventConsumer>()
            .AddConsumer<EncounterFinishedEvent, EncounterFinishedEventConsumer>()
            .AddConsumer<ReportReadyEvent, ReportReadyEventConsumer>();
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