using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a facility is suspended, resumed or closed.
/// </summary>
public sealed record FacilityStatusChangedEvent(
    Guid FacilityId,
    string Status,
    DateTimeOffset ChangedAt) : EventBase(ChangedAt);