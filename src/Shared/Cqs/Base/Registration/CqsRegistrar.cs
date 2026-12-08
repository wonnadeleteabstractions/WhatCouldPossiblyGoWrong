using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Behaviors;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Extensions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Registration.Configuration;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Registration;

/// <summary>
///     Registrar for handlers and validators.
/// </summary>
public static class CqsRegistrar
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Registers validators, command/query handlers from the specified assembly,
        ///     and configures the CQS pipeline behaviors.
        /// </summary>
        public IServiceCollection AddCqs(Action<CqsOptions> configureOptions)
        {
            var cqsOptions = new CqsOptions();
            configureOptions(cqsOptions);

            if (cqsOptions.Assembly is null)
            {
                throw new InvalidOperationException(
                    $"Assembly must be specified. Use {nameof(cqsOptions.FromAssembly)}() method in configuration.");
            }

            services
                .AddMediatR(cfg =>
                {
                    cfg.RegisterServicesFromAssembly(cqsOptions.Assembly);
                })
                .AddCqsHandlersFromAssembly(cqsOptions.Assembly);

            if (cqsOptions.AuthorizationEnabled)
            {
                services.AddAuthorizationBehavior();
            }
            if (cqsOptions.ValidationEnabled)
            {
                services.AddValidationBehavior();
            }
            if (cqsOptions.LoggingEnabled)
            {
                services.AddLoggingBehavior();
            }
            if (cqsOptions.PerformanceEnabled)
            {
                services.AddPerformanceBehavior();
            }
            if (cqsOptions.CachingEnabled)
            {
                services.AddCachingBehavior();
            }
            if (cqsOptions.TransactionsEnabled)
            {
                services.AddTransactionalBehavior();
            }

            return services;
        }

        /// <summary>
        ///     Registers the logging pipeline behavior.
        /// </summary>
        public IServiceCollection AddLoggingBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>)));
            return services;
        }

        /// <summary>
        ///     Registers the performance tracking pipeline behavior.
        /// </summary>
        public IServiceCollection AddPerformanceBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>)));
            return services;
        }

        /// <summary>
        ///     Registers the caching pipeline behavior.
        /// </summary>
        public IServiceCollection AddCachingBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>)));
            return services;
        }

        /// <summary>
        ///     Registers the validation pipeline behavior.
        /// </summary>
        public IServiceCollection AddValidationBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)));
            return services;
        }

        /// <summary>
        ///     Registers the transactional pipeline behavior.
        /// </summary>
        public IServiceCollection AddTransactionalBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(TransactionalBehavior<,>)));
            return services;
        }

        /// <summary>
        ///     Registers the authorization pipeline behavior.
        /// </summary>
        public IServiceCollection AddAuthorizationBehavior()
        {
            services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>)));
            return services;
        }
    }
}