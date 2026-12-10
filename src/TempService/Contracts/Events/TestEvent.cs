using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.TempService.Contracts.Events;

/// <summary>
///     Test event that produces a notification.
/// </summary>
public sealed record TestEvent(
    Guid RecipientUserId,
    string? RecipientEmail,
    string UserName,
    string Message,
    DateTimeOffset OccurredAt) : EventBase(OccurredAt);