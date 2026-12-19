namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to record an allergy.
/// </summary>
public sealed record RecordAllergyRequest(
    string Substance,
    string Reaction,
    bool IsCritical);