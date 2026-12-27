using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a facility is added to the registry.
/// </summary>
public sealed record FacilityRegisteredEvent(
    Guid FacilityId,
    string Name,
    string Type,
    DateTimeOffset RegisteredAt) : EventBase(RegisteredAt);