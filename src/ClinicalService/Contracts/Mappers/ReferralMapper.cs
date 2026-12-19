using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Mappers;

/// <summary>
///     Maps referrals to their response representation.
/// </summary>
public static class ReferralMapper
{
    /// <summary>
    ///     Maps a referral to its response representation.
    /// </summary>
    /// <param name="referral">The referral.</param>
    /// <param name="now">Current UTC time, used to tell whether the referral has expired.</param>
    public static ReferralResponse ToResponse(this Referral referral, DateTimeOffset now) =>
        new(
            referral.Id.Value,
            referral.PatientId.Value,
            referral.IssuedByDoctorId.Value,
            referral.Speciality.Value,
            referral.Reason.Value,
            referral.Status.ToString(),
            referral.IsExpired(now),
            referral.IssuedAt.Value,
            referral.ValidUntil.Value,
            referral.UsedInEncounterId?.Value,
            referral.UsedAt?.Value);
}
