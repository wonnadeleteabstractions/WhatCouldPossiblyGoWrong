using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetPatientReferrals;

/// <summary>
///     Handles <see cref="GetPatientReferralsQuery"/>.
/// </summary>
public sealed class GetPatientReferralsQueryHandler(
    IReferralService referralService,
    TimeProvider timeProvider) : IQueryHandler<GetPatientReferralsQuery, PagedResponse<ReferralResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<ReferralResponse>> Handle(
        GetPatientReferralsQuery request,
        CancellationToken cancellationToken)
    {
        return await referralService.GetPatientReferralsAsync(
            request.PatientId,
            request.RequesterId,
            request.Status,
            request.PageNumber,
            request.PageSize,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}