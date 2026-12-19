using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a patient revokes a doctor's access to their medical card.
/// </summary>
public sealed record MedicalCardAccessRevokedEvent(
    Guid PatientId,
    Guid DoctorId,
    Guid AccessGrantId,
    DateTimeOffset RevokedAt) : EventBase(RevokedAt);