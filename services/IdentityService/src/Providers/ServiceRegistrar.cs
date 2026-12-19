using Keycloak.AuthServices.Sdk.Kiota;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Emails;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Providers;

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
                .AddKeycloakClients(configuration);

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services.
        /// </summary>
        public IServiceCollection AddServices()
        {
            services
                .AddScoped<IUserService, UserService>()
                .AddScoped<IIdentityService, KeycloakIdentityService>()
                .AddScoped<IEmailVerificationTokenService, EmailVerificationTokenService>()
                .AddSingleton(TimeProvider.System);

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
                .AddSingleton<IdentityDbContextSettings>()
                .AddPostgres<IdentityDbContext, IdentityDbContextConfigurator>()
                .AddTransactionalScope<IdentityDbContext>(HandlersAssemblyMarker.Assembly);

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
        ///     Adds Applications.Services options.
        /// </summary>
        public IServiceCollection AddOptions(IConfiguration configuration)
        {
            services
                .AddOptions<KeycloakOptions>()
                .Bind(configuration.GetSection(KeycloakOptions.SectionName))
                .ValidateOnStart();

            services
                .AddOptions<EmailVerificationOptions>()
                .Bind(configuration.GetSection(EmailVerificationOptions.SectionName))
                .ValidateOnStart();

            return services;
        }

        /// <summary>
        ///     Adds Keycloak token and Admin API clients.
        /// </summary>
        /// <remarks>
        ///     The token client talks to the realm endpoints, while the Admin API client
        ///     is authorized with the service account token of the same confidential client.
        /// </remarks>
        public IServiceCollection AddKeycloakClients(IConfiguration configuration)
        {
            var options = configuration
                .GetSection(KeycloakOptions.SectionName)
                .Get<KeycloakOptions>()
                ?? throw new InvalidOperationException(
                    $"Section '{KeycloakOptions.SectionName}' is not configured.");

            var authServerUrl = options.AuthServerUrl.TrimEnd('/');

            services
                .AddHttpClient(KeycloakIdentityService.HttpClientName, client =>
                {
                    client.BaseAddress = new Uri($"{authServerUrl}/realms/{options.Realm}/");
                });

            services
                .AddSingleton<KeycloakServiceAccountTokenProvider>()
                .AddTransient<KeycloakAdminAuthorizationHandler>()
                .AddScoped<KeycloakTokenClient>();

            services
                .AddKeycloakAdminHttpClient(new KeycloakAdminClientOptions
                {
                    AuthServerUrl = $"{authServerUrl}/",
                    Realm = options.Realm,
                    Resource = options.Resource
                })
                .AddHttpMessageHandler<KeycloakAdminAuthorizationHandler>();

            return services;
        }
    }
}
