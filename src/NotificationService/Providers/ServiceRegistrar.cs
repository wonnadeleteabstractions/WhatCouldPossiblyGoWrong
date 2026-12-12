using Grpc.Core;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;
using WhatCouldPossiblyGoWrong.StaticService.Contracts.Grpc;

namespace WhatCouldPossiblyGoWrong.NotificationService.Providers;

/// <summary>
///     Registers services.
/// </summary>
public static class ServiceRegistrar
{
    extension (IServiceCollection services)
    { 
        /// <summary>
        ///     Adds all services.
        /// </summary>
        public IServiceCollection AddAllLayers(
            IConfiguration configuration,
            Action<RabbitMqConsumerBuilder>? consumers = null)
        {
            services
                .AddServices()
                .AddHandlers()
                .AddDataAccess()
                .AddOptions(configuration)
                .AddBroker(configuration, consumers)
                .AddStaticServiceClient();

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services. 
        /// </summary>
        public IServiceCollection AddServices()
        {
            services
                .AddScoped<INotificationService, Applications.Services.NotificationService>()
                .AddScoped<IEmailNotifier, SmtpEmailNotifier>()
                .AddScoped<IRealtimeNotifier, EmptyRealtimeNotifier>()
                .AddScoped<IEmailTemplateStorage, GrpcEmailTemplateStorage>()
                .AddScoped<INotificationTextStorage, GrpcNotificationTextStorage>()
                .AddScoped<StaticFileClient>()
                .AddSingleton<StaticContentCache>()
                .AddSingleton(TimeProvider.System)
                .AddMemoryCache();

            return services;
        }

        /// <summary>
        ///     Adds Applications.Handlers.
        /// </summary>
        public IServiceCollection AddHandlers()
        {
            services.AddCqs(options =>
            {
                options
                    .FromAssembly(HandlersAssemblyMarker.Assembly)
                    .UseValidation()
                    .UseTransactions();
            });

            return services;
        }

        /// <summary>
        ///     Adds Infrastructures.DataAccess.
        /// </summary>
        public IServiceCollection AddDataAccess()
        {
            services
                .AddSingleton<NotificationDbContextSettings>()
                .AddPostgres<NotificationDbContext, NotificationDbContextConfigurator>()
                .AddTransactionalScope<NotificationDbContext>(HandlersAssemblyMarker.Assembly);

            return services;
        }

        /// <summary>
        ///     Adds Shared.RabbitMq.
        /// </summary>
        public IServiceCollection AddBroker(
            IConfiguration configuration,
            Action<RabbitMqConsumerBuilder>? consumers = null)
        {
            services.AddRabbitMq(configuration, consumers);
            return services;
        }

        /// <summary>
        ///     Adds background jobs.
        /// </summary>
        public IServiceCollection AddBackgroundJobs()
        {
            services
                .AddScoped<EmailDeliveryProcessor>()
                .AddScoped<NotificationCleanupService>();

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services options.
        /// </summary>
        public IServiceCollection AddOptions(IConfiguration configuration)
        {
            services
                .AddOptions<SmtpOptions>()
                .Bind(configuration.GetSection(SmtpOptions.SectionName));

            services
                .AddOptions<BackgroundJobsOptions>()
                .Bind(configuration.GetSection(BackgroundJobsOptions.SectionName));

            services
                .AddOptions<StaticServiceOptions>()
                .Bind(configuration.GetSection(StaticServiceOptions.SectionName));

            return services;
        }

        public IServiceCollection AddStaticServiceClient()
        {
            services
                .AddGrpcClient<StaticFiles.StaticFilesClient>((provider, client) =>
                {
                    var options = provider.GetRequiredService<IOptions<StaticServiceOptions>>().Value;
                    client.Address = new Uri(options.Address);
                })
                .ConfigureChannel(channel =>
                {
                    channel.ServiceConfig = new ServiceConfig
                    {
                        MethodConfigs =
                        {
                            new MethodConfig
                            {
                                Names = { MethodName.Default },
                                RetryPolicy = new RetryPolicy
                                {
                                    MaxAttempts = 3,
                                    InitialBackoff = TimeSpan.FromMilliseconds(200),
                                    MaxBackoff = TimeSpan.FromSeconds(2),
                                    BackoffMultiplier = 2,
                                    RetryableStatusCodes = { StatusCode.Unavailable}
                                }
                            }
                        }
                    };
                });

            return services;
        }
    }
}