using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a doctor takes emergency access to a patient's medical card.
/// </summary>
public sealed record MedicalCardEmergencyAccessGrantedEvent(
    Guid PatientId,
    Guid DoctorId,
    Guid AccessGrantId,
    string Reason,
    DateTimeOffset ExpiresAt,
    DateTimeOffset GrantedAt) : EventBase(GrantedAt);