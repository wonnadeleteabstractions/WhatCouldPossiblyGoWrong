using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;

/// <summary>
///     Published after a practitioner is employed at a facility.
/// </summary>
public sealed record PractitionerEmployedEvent(
    Guid PractitionerId,
    Guid UserId,
    Guid FacilityId,
    Guid EmploymentId,
    DateOnly StartsOn,
    DateTimeOffset EmployedAt) : EventBase(EmployedAt);