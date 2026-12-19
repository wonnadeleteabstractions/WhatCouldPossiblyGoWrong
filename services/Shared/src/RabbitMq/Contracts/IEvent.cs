namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

/// <summary>
///     Represents an event.
/// </summary>
public interface IEvent
{
    /// <summary>
    ///     Event ID.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    ///     Date and time when the event occurred.
    /// </summary>
    DateTimeOffset OccurredAt { get; }
}