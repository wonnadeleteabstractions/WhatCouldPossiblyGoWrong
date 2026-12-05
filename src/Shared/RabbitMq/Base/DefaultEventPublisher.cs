using MassTransit;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq;

/// <summary>
///     Publishes events through RabbitMQ.
/// </summary>
public sealed class DefaultEventPublisher(
    IPublishEndpoint publishEndpoint) : IEventPublisher
{
    /// <inheritdoc />
    public async Task PublishAsync<TEvent>(
        TEvent @event,
        CancellationToken cancellationToken)
        where TEvent : class, IEvent
    {
        await publishEndpoint.Publish(@event, cancellationToken);
    }
}