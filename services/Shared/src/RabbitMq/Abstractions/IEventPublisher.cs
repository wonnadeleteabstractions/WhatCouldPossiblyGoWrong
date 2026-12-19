using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

/// <summary>
///     Publishes events.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<TEvent>(
       TEvent @event,
       CancellationToken cancellationToken)
       where TEvent : class, IEvent;
}