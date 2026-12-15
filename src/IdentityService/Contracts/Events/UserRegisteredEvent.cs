using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;

/// <summary>
///     Published after a user has been registered. Carries no secrets.
/// </summary>
public sealed record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    DateTimeOffset RegisteredAt) : EventBase(RegisteredAt);