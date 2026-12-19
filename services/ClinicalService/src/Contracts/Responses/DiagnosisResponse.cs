namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a diagnosis response.
/// </summary>
public sealed record DiagnosisResponse(
    Guid Id,
    string Icd10Code,
    string Name,
    string Certainty,
    bool IsPrimary,
    DateTimeOffset CreatedAt);