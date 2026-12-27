using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after an employment of a practitioner at a facility ends.
/// </summary>
public sealed record EmploymentEndedEvent(
    Guid PractitionerId,
    Guid UserId,
    Guid FacilityId,
    Guid EmploymentId,
    DateOnly EndsOn,
    DateTimeOffset EndedAt) : EventBase(EndedAt);