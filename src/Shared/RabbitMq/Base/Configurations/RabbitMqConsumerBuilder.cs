using MassTransit;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;

/// <summary>
///     Builds a collection of RabbitMQ consumer registrations.
/// </summary>
public sealed class RabbitMqConsumerBuilder
{
    private readonly List<ConsumerRegistration> _consumers = [];

    /// <summary>
    ///     Registered consumers.
    /// </summary>
    public IReadOnlyCollection<ConsumerRegistration> Consumers => _consumers.AsReadOnly();

    private RabbitMqConsumerBuilder()
    {
    }

    public static RabbitMqConsumerBuilder CreateBuilder() => new();

    /// <summary>
    ///     Adds a consumer for the specified event type.
    /// </summary>
    public RabbitMqConsumerBuilder AddConsumer<TEvent, TConsumer>(
        Action<IRabbitMqReceiveEndpointConfigurator>? configure = null)
        where TConsumer : class, IConsumer<TEvent>, IEventConsumer<TEvent>
        where TEvent : class, IEvent
    {
        _consumers.Add(new ConsumerRegistration(
            typeof(TConsumer),
            (endpointCfg, context) =>
            {
                endpointCfg.ConfigureConsumer<TConsumer>(context);
                configure?.Invoke(endpointCfg);
            }));

        return this;
    }
}