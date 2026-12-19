using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a vaccination is recorded in a patient's medical card.
/// </summary>
public sealed record VaccinationRecordedEvent(
    Guid PatientId,
    Guid VaccinationId,
    string Vaccine,
    int Dose,
    DateTimeOffset AdministeredAt,
    DateTimeOffset RecordedAt) : EventBase(RecordedAt);