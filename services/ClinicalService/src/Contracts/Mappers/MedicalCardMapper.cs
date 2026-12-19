using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Mappers;

/// <summary>
///     Maps medical cards and their entries to response representations.
/// </summary>
public static class MedicalCardMapper
{
    /// <summary>
    ///     Maps a medical card to its response representation.
    /// </summary>
    /// <param name="medicalCard">The medical card.</param>
    /// <param name="now">Current UTC time, used to tell active access grants.</param>
    /// <param name="includeAccessGrants">Whether to include access grants (only for the card's patient).</param>
    public static MedicalCardResponse ToResponse(
        this MedicalCard medicalCard,
        DateTimeOffset now,
        bool includeAccessGrants) =>
        new(
            medicalCard.Id.Value,
            medicalCard.PatientId.Value,
            medicalCard.BloodType?.ToString(),
            medicalCard.HasCriticalAllergies,
            medicalCard.CreatedAt.Value,
            medicalCard.Allergies
                .OrderByDescending(a => a.RecordedAt.Value)
                .Select(a => a.ToResponse())
                .ToList(),
            medicalCard.Vaccinations
                .OrderByDescending(v => v.AdministeredAt.Value)
                .Select(v => v.ToResponse())
                .ToList(),
            includeAccessGrants
                ? medicalCard.AccessGrants
                    .OrderByDescending(g => g.GrantedAt.Value)
                    .Select(g => g.ToResponse(now))
                    .ToList()
                : null);

    /// <summary>
    ///     Maps an allergy to its response representation.
    /// </summary>
    public static AllergyResponse ToResponse(this Allergy allergy) =>
        new(
            allergy.Id.Value,
            allergy.Substance.Value,
            allergy.Reaction.Value,
            allergy.IsCritical,
            allergy.Status.ToString(),
            allergy.RecordedByDoctorId.Value,
            allergy.RecordedAt.Value);

    /// <summary>
    ///     Maps a vaccination to its response representation.
    /// </summary>
    public static VaccinationResponse ToResponse(this Vaccination vaccination) =>
        new(
            vaccination.Id.Value,
            vaccination.Vaccine.Value,
            vaccination.Dose.Value,
            vaccination.PerformerId.Value,
            vaccination.AdministeredAt.Value,
            vaccination.IsEnteredInError,
            vaccination.CreatedAt.Value);

    /// <summary>
    ///     Maps an access grant to its response representation.
    /// </summary>
    public static AccessGrantResponse ToResponse(this AccessGrant accessGrant, DateTimeOffset now) =>
        new(
            accessGrant.Id.Value,
            accessGrant.DoctorId.Value,
            accessGrant.Basis.ToString(),
            accessGrant.Reason?.Value,
            accessGrant.GrantedAt.Value,
            accessGrant.ExpiresAt.Value,
            accessGrant.RevokedAt?.Value,
            accessGrant.IsActive(UtcTimestamp.Of(now)));
}
