using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;

/// <summary>
///     Defines referral operations.
/// </summary>
public interface IReferralService
{
    /// <summary>
    ///     Issues a referral to a specialist. The doctor needs active access to the patient's medical card.
    /// </summary>
    Task<ReferralResponse> IssueAsync(
        Guid patientId,
        Guid doctorId,
        string speciality,
        string reason,
        DateTimeOffset validUntil,
        DateTimeOffset issuedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a referral for its patient, its issuing doctor,
    ///     or a doctor with active access to the patient's medical card.
    /// </summary>
    Task<ReferralResponse> GetAsync(
        Guid referralId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a paginated list of the patient's referrals.
    /// </summary>
    Task<PagedResponse<ReferralResponse>> GetPatientReferralsAsync(
        Guid patientId,
        Guid requesterId,
        ReferralStatus? status,
        int pageNumber,
        int pageSize,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Cancels an unused referral. Allowed only to the doctor who issued it.
    /// </summary>
    Task<ReferralResponse> CancelAsync(
        Guid referralId,
        Guid doctorId,
        DateTimeOffset now,
        CancellationToken cancellationToken);
}