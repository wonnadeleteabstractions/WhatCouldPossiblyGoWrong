namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a medical card response.
/// </summary>
public sealed record MedicalCardResponse(
    Guid Id,
    Guid PatientId,
    string? BloodType,
    bool HasCriticalAllergies,
    DateTimeOffset CreatedAt,
    IReadOnlyList<AllergyResponse> Allergies,
    IReadOnlyList<VaccinationResponse> Vaccinations,
    IReadOnlyList<AccessGrantResponse>? AccessGrants);
