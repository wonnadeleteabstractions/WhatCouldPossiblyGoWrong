namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents an allergy response.
/// </summary>
public sealed record AllergyResponse(
    Guid Id,
    string Substance,
    string Reaction,
    bool IsCritical,
    string Status,
    Guid RecordedByDoctorId,
    DateTimeOffset RecordedAt);
