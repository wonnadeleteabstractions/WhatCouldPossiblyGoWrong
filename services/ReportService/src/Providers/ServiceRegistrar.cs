using Grpc.Core;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Grpc;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;
using WhatCouldPossiblyGoWrong.StaticService.Contracts.Grpc;

namespace WhatCouldPossiblyGoWrong.ReportService.Providers;

/// <summary>
///     Registers services.
/// </summary>
public static class ServiceRegistrar
{
    extension(IServiceCollection services)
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
                .AddGrpcClients()
                .AddClinicalClient();

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services.
        /// </summary>
        public IServiceCollection AddServices()
        {
            services
                .AddScoped<IReportExportService, ReportExportService>()
                .AddScoped<IDocumentTemplateProvider, GrpcDocumentTemplateProvider>()
                .AddScoped<IReportFileStorage, GrpcReportFileStorage>()
                .AddSingleton<IPdfFormRenderer, PdfFormRenderer>()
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
                    .UseAuthorization()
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
                .AddSingleton<ReportDbContextSettings>()
                .AddPostgres<ReportDbContext, ReportDbContextConfigurator>()
                .AddTransactionalScope<ReportDbContext>(HandlersAssemblyMarker.Assembly);

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services options.
        /// </summary>
        public IServiceCollection AddOptions(IConfiguration configuration)
        {
            services
                .AddOptions<ClinicalServiceOptions>()
                .Bind(configuration.GetSection(ClinicalServiceOptions.SectionName));

            services
                .AddOptions<StaticServiceOptions>()
                .Bind(configuration.GetSection(StaticServiceOptions.SectionName));

            services
                .AddOptions<BlobServiceOptions>()
                .Bind(configuration.GetSection(BlobServiceOptions.SectionName));

            services
                .AddOptions<ReportOptions>()
                .Bind(configuration.GetSection(ReportOptions.SectionName));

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
        ///     Adds gRPC clients of the static service (document templates) and the blob service (generated reports).
        /// </summary>
        public IServiceCollection AddGrpcClients()
        {
            services
                .AddGrpcClient<StaticFiles.StaticFilesClient>((provider, client) =>
                {
                    var options = provider.GetRequiredService<IOptions<StaticServiceOptions>>().Value;
                    client.Address = new Uri(options.Address);
                })
                .ConfigureChannel(channel => channel.ServiceConfig = CreateRetryConfig());

            services
                .AddGrpcClient<BlobFiles.BlobFilesClient>((provider, client) =>
                {
                    var options = provider.GetRequiredService<IOptions<BlobServiceOptions>>().Value;
                    client.Address = new Uri(options.Address);
                })
                .ConfigureChannel(channel => channel.ServiceConfig = CreateRetryConfig());

            return services;
        }

        /// <summary>
        ///     Adds the REST client of the clinical service.
        /// </summary>
        public IServiceCollection AddClinicalClient()
        {
            services.TryAddScoped<IAccessTokenAccessor, NoAccessTokenAccessor>();
            services.AddTransient<ForwardAccessTokenHandler>();

            services
                .AddHttpClient<IClinicalRecordsClient, HttpClinicalRecordsClient>((provider, client) =>
                {
                    var options = provider.GetRequiredService<IOptions<ClinicalServiceOptions>>().Value;
                    client.BaseAddress = new Uri(options.Address.TrimEnd('/') + "/");
                    client.Timeout = Timeout.InfiniteTimeSpan;
                })
                .AddHttpMessageHandler<ForwardAccessTokenHandler>()
                .AddStandardResilienceHandler()
                .Configure((resilience, provider) =>
                {
                    var options = provider.GetRequiredService<IOptions<ClinicalServiceOptions>>().Value;
                    var attempts = options.RetryCount + 1;

                    resilience.Retry.MaxRetryAttempts = options.RetryCount;
                    resilience.AttemptTimeout.Timeout = options.RequestTimeout;
                    resilience.TotalRequestTimeout.Timeout = (options.RequestTimeout * attempts) + TimeSpan.FromSeconds(5 * attempts);
                    resilience.CircuitBreaker.SamplingDuration = TimeSpan.FromTicks(
                        Math.Max(TimeSpan.FromSeconds(30).Ticks, options.RequestTimeout.Ticks * 2));
                });

            return services;
        }
    }

    private static ServiceConfig CreateRetryConfig() =>
        new()
        {
            MethodConfigs =
            {
                new MethodConfig
                {
                    Names = { MethodName.Default },
                    RetryPolicy = new RetryPolicy
                    {
                        MaxAttempts = 4,
                        InitialBackoff = TimeSpan.FromMilliseconds(200),
                        MaxBackoff = TimeSpan.FromSeconds(2),
                        BackoffMultiplier = 2,
                        RetryableStatusCodes = { StatusCode.Unavailable, StatusCode.ResourceExhausted }
                    }
                }
            }
        };
}