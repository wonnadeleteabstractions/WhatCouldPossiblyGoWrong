using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after an allergy is recorded in a patient's medical card.
/// </summary>
public sealed record AllergyRecordedEvent(
    Guid PatientId,
    Guid AllergyId,
    string Substance,
    string Reaction,
    bool IsCritical,
    DateTimeOffset RecordedAt) : EventBase(RecordedAt);