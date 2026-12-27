using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a practitioner is deactivated and their ongoing employments end.
/// </summary>
public sealed record PractitionerDeactivatedEvent(
    Guid PractitionerId,
    Guid UserId,
    DateOnly EndsOn,
    DateTimeOffset DeactivatedAt) : EventBase(DeactivatedAt);