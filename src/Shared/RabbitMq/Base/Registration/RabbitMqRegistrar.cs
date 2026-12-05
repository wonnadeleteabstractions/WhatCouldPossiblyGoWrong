using MassTransit;
using MassTransit.Observables;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Options;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;

/// <summary>
///     Registers RabbitMQ services.
/// </summary>
public static class RabbitMqRegistrar
{
    /// <summary>
    ///     Adds RabbitMQ messaging and event publishing.
    /// </summary>
    public static IServiceCollection AddRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<RabbitMqConsumerBuilder>? configure = null)
    {
        var options = configuration
            .GetSection(RabbitMqOptions.SectionName)
            .Get<RabbitMqOptions>()
            ?? throw new InvalidOperationException(
                $"Section '{RabbitMqOptions.SectionName}' is not configured.");

        var consumerBuilder = RabbitMqConsumerBuilder.CreateBuilder();
        configure?.Invoke(consumerBuilder);

        services
            .AddMassTransit(cfg =>
            {
                foreach (var consumer in consumerBuilder.Consumers)
                {
                    cfg.AddConsumer(consumer.ConsumerType);
                }

                cfg.SetKebabCaseEndpointNameFormatter();
                cfg.AddTelemetryListener();

                cfg.UsingRabbitMq((context, rabbitMqCfg) =>
                {
                    rabbitMqCfg.Host(
                        options.HostName,
                        (ushort)options.Port,
                        options.VirtualHost,
                        hostCfg =>
                        {
                            hostCfg.Username(options.Username);
                            hostCfg.Password(options.Password);
                        });

                    rabbitMqCfg.UseMessageRetry(retryCfg =>
                    {
                        retryCfg.Exponential(
                            retryLimit: options.RetryLimit,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(30),
                            intervalDelta: TimeSpan.FromSeconds(5));
                    });

                    // How many messages can be processed concurrently by the consumer.
                    rabbitMqCfg.ConcurrentMessageLimit = options.ConcurrentMessageLimit;
                    // How many messages can be prefetched from the broker to the consumer.
                    rabbitMqCfg.PrefetchCount = options.PrefetchCount;

                    // For observability later.
                    // TODO: Delete this comment when observability is implemented.
                    rabbitMqCfg.ConnectSendObserver(new SendObservable());
                    rabbitMqCfg.ConnectReceiveObserver(new ReceiveObservable());

                    rabbitMqCfg.ConfigureEndpoints(context);

                    // Tech debt: this is a temp solution.
                    foreach (var consumer in consumerBuilder.Consumers.Where(c => c.ConfigureEndpoint is not null))
                    {
                        var endpointNameFormatter = context.GetRequiredService<IEndpointNameFormatter>();

                        var consumerMethod = typeof(IEndpointNameFormatter)
                            .GetMethod(nameof(IEndpointNameFormatter.Consumer), Type.EmptyTypes)!
                            .MakeGenericMethod(consumer.ConsumerType);

                        var endpointName = (string)consumerMethod.Invoke(endpointNameFormatter, null)!;

                        rabbitMqCfg.ReceiveEndpoint(endpointName, endpointCfg =>
                        {
                            consumer.ConfigureEndpoint!(endpointCfg, context);
                        });
                    }
                });
            })
            .AddScoped<IEventPublisher, DefaultEventPublisher>();

        return services;
    }
}