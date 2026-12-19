namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to establish a diagnosis (certainty: Provisional, Confirmed or Refuted).
/// </summary>
public sealed record AddDiagnosisRequest(
    string Icd10Code,
    string Name,
    string Certainty,
    bool IsPrimary);