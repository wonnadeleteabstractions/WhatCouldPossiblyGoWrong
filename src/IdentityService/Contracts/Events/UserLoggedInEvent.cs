using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;

/// <summary>
///     Published after a successful sign-in.
/// </summary>
public sealed record UserLoggedInEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string? IpAddress,
    string? UserAgent,
    DateTimeOffset LoggedInAt) : EventBase(LoggedInAt);