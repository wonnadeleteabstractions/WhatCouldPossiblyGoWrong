using MassTransit;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Configurations;

/// <summary>
///     RabbitMQ consumer registration container.
/// </summary>
public sealed record ConsumerRegistration(
    Type ConsumerType,
    Action<IRabbitMqReceiveEndpointConfigurator, IBusRegistrationContext>? ConfigureEndpoint = null);