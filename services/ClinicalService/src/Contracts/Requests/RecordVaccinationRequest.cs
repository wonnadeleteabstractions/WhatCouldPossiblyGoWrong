namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to record an administered vaccination.
/// </summary>
public sealed record RecordVaccinationRequest(
    string Vaccine,
    int Dose,
    DateTimeOffset AdministeredAt);