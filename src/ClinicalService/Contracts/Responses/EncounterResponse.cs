namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents an encounter response.
/// </summary>
public sealed record EncounterResponse(
    Guid Id,
    Guid PatientId,
    Guid DoctorId,
    Guid FacilityId,
    Guid? ReferralId,
    string? CaseName,
    string? Complaints,
    string? Notes,
    string? Vitals,
    string Status,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt,
    Guid? PrimaryDiagnosisId,
    IReadOnlyList<DiagnosisResponse> Diagnoses);