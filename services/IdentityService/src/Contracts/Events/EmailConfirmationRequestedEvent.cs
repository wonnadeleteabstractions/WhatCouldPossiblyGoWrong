using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;

/// <summary>
///     Requests an email confirmation letter. Contains a secret link: only NotificationService should consume it.
/// </summary>
public sealed record EmailConfirmationRequestedEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string Link,
    DateTimeOffset ExpiresAt,
    DateTimeOffset OccuredAt) : EventBase(OccuredAt);