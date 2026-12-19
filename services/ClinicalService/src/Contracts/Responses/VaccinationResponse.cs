namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a vaccination response.
/// </summary>
public sealed record VaccinationResponse(
    Guid Id,
    string Vaccine,
    int Dose,
    Guid PerformerId,
    DateTimeOffset AdministeredAt,
    bool IsEnteredInError,
    DateTimeOffset CreatedAt);
