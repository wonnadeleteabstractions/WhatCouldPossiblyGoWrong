namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a medical card response.
/// </summary>
/// <param name="AccessGrants">Access grants; returned only to the card's patient, otherwise <c>null</c>.</param>
public sealed record MedicalCardResponse(
    Guid Id,
    Guid PatientId,
    string? BloodType,
    bool HasCriticalAllergies,
    DateTimeOffset CreatedAt,
    IReadOnlyList<AllergyResponse> Allergies,
    IReadOnlyList<VaccinationResponse> Vaccinations,
    IReadOnlyList<AccessGrantResponse>? AccessGrants);
