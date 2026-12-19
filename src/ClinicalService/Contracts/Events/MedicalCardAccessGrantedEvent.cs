using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a patient grants a doctor access to their medical card.
/// </summary>
public sealed record MedicalCardAccessGrantedEvent(
    Guid PatientId,
    Guid DoctorId,
    Guid AccessGrantId,
    DateTimeOffset ExpiresAt,
    DateTimeOffset GrantedAt) : EventBase(GrantedAt);