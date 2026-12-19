namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

/// <summary>
///     Provides the base event information.
/// </summary>
public abstract record EventBase(
    DateTimeOffset OccurredAt) : IEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.CreateVersion7();
}