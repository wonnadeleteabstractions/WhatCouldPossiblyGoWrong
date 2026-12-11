using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.StaticService.Providers;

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
        public IServiceCollection AddAllLayers(IConfiguration configuration)
        {
            services
                .AddServices()
                .AddHandlers()
                .AddStorage(configuration);

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services.
        /// </summary>
        public IServiceCollection AddServices()
        {
            services.AddScoped<IStaticFileService, StaticFileService>();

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
                    .UseValidation();
            });

            return services;
        }

        /// <summary>
        ///     Adds Infrastructures.Storage.
        /// </summary>
        public IServiceCollection AddStorage(IConfiguration configuration)
        {
            services
                .AddOptions<StaticStorageOptions>()
                .Bind(configuration.GetSection(StaticStorageOptions.SectionName));

            services.AddSingleton<IStaticFileStorage, FileSystemStaticFileStorage>();

            return services;
        }
    }
}