using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Mappers;

/// <summary>
///     Maps encounters and diagnoses to their response representations.
/// </summary>
public static class EncounterMapper
{
    /// <summary>
    ///     Maps an encounter to its response representation.
    /// </summary>
    public static EncounterResponse ToResponse(this Encounter encounter) =>
        new(
            encounter.Id.Value,
            encounter.PatientId.Value,
            encounter.DoctorId.Value,
            encounter.FacilityId.Value,
            encounter.ReferralId?.Value,
            encounter.CaseName?.Value,
            encounter.Complaints?.Value,
            encounter.Notes?.Value,
            encounter.Vitals?.Value,
            encounter.Status.ToString(),
            encounter.StartedAt.Value,
            encounter.FinishedAt?.Value,
            encounter.PrimaryDiagnosis?.Id.Value,
            encounter.Diagnoses
                .OrderBy(d => d.CreatedAt.Value)
                .Select(d => d.ToResponse())
                .ToList());

    /// <summary>
    ///     Maps a diagnosis to its response representation.
    /// </summary>
    public static DiagnosisResponse ToResponse(this Diagnosis diagnosis) =>
        new(
            diagnosis.Id.Value,
            diagnosis.Icd10Code.Value,
            diagnosis.Name.Value,
            diagnosis.Certainty.ToString(),
            diagnosis.IsPrimary,
            diagnosis.CreatedAt.Value);
}