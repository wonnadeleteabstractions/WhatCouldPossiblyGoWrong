using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;

namespace WhatCouldPossiblyGoWrong.RegistryService.Providers;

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
                .AddBroker(configuration, consumers);

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services.
        /// </summary>
        public IServiceCollection AddServices()
        {
            services
                .AddScoped<IFacilityService, FacilityService>()
                .AddScoped<IPractitionerService, PractitionerService>()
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
                .AddSingleton<RegistryDbContextSettings>()
                .AddPostgres<RegistryDbContext, RegistryDbContextConfigurator>()
                .AddTransactionalScope<RegistryDbContext>(HandlersAssemblyMarker.Assembly);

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
    }
}