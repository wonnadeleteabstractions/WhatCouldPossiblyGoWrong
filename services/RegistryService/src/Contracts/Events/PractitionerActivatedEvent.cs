using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a deactivated practitioner is activated again.
/// </summary>
public sealed record PractitionerActivatedEvent(
    Guid PractitionerId,
    Guid UserId,
    string Profession,
    DateTimeOffset ActivatedAt) : EventBase(ActivatedAt);