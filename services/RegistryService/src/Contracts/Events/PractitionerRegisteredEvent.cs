using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a practitioner is added to the registry.
/// </summary>
public sealed record PractitionerRegisteredEvent(
    Guid PractitionerId,
    Guid UserId,
    string Profession,
    DateTimeOffset RegisteredAt) : EventBase(RegisteredAt);