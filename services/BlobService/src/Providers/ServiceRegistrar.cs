using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.Configurators;
using WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.DbContexts;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Registration;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Registration;

namespace WhatCouldPossiblyGoWrong.BlobService.Providers;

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
                .AddDataAccess()
                .AddStorage(configuration);

            return services;
        }

        /// <summary>
        ///     Adds Applications.Services.
        /// </summary>
        public IServiceCollection AddServices()
        {
            services
                .AddScoped<IStoredFileService, StoredFileService>()
                .AddSingleton<IBlobUrlSigner, MinioBlobUrlSigner>()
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
                .AddSingleton<BlobDbContextSettings>()
                .AddPostgres<BlobDbContext, BlobDbContextConfigurator>()
                .AddTransactionalScope<BlobDbContext>(HandlersAssemblyMarker.Assembly, TransactionMode.SaveChanges);

            return services;
        }

        /// <summary>
        ///     Adds Shared.BlobStorage and its options.
        /// </summary>
        public IServiceCollection AddStorage(IConfiguration configuration)
        {
            services
                .AddOptions<BlobServiceOptions>()
                .Bind(configuration.GetSection(BlobServiceOptions.SectionName));

            services.AddBlobStorage(configuration);

            return services;
        }
    }
}