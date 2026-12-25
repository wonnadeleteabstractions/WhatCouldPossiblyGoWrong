using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Reads clinical records from the ClinicalService REST API on behalf of the current user,
///     so ClinicalService applies its own access rules.
/// </summary>
public interface IClinicalRecordsClient
{
    /// <summary>
    ///     GET patients/{patientId}/medical-card.
    /// </summary>
    Task<MedicalCardResponse> GetMedicalCardAsync(Guid patientId, CancellationToken cancellationToken);

    /// <summary>
    ///     GET encounters/{encounterId}.
    /// </summary>
    Task<EncounterResponse> GetEncounterAsync(Guid encounterId, CancellationToken cancellationToken);

    /// <summary>
    ///     GET referrals/{referralId}.
    /// </summary>
    Task<ReferralResponse> GetReferralAsync(Guid referralId, CancellationToken cancellationToken);
}