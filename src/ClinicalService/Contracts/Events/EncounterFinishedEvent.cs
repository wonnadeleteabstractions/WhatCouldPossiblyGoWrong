using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a doctor finishes an encounter.
/// </summary>
public sealed record EncounterFinishedEvent(
    Guid PatientId,
    Guid EncounterId,
    string? CaseName,
    string? PrimaryDiagnosisCode,
    string? PrimaryDiagnosisName,
    DateTimeOffset FinishedAt) : EventBase(FinishedAt);