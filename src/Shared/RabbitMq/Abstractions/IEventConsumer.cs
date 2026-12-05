using MassTransit;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

/// <summary>
///     Consumes events.
/// </summary>
public interface IEventConsumer<TEvent>
    : IConsumer<TEvent>
    where TEvent : class, IEvent;