using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Providers;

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
                .AddScoped<IMedicalCardService, MedicalCardService>()
                .AddScoped<IReferralService, ReferralService>()
                .AddScoped<IEncounterService, EncounterService>()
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
                .AddSingleton<ClinicalDbContextSettings>()
                .AddPostgres<ClinicalDbContext, ClinicalDbContextConfigurator>()
                .AddTransactionalScope<ClinicalDbContext>(HandlersAssemblyMarker.Assembly);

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