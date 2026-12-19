using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetReferral;

/// <summary>
///     Handles <see cref="GetReferralQuery"/>.
/// </summary>
public sealed class GetReferralQueryHandler(
    IReferralService referralService,
    TimeProvider timeProvider) : IQueryHandler<GetReferralQuery, ReferralResponse>
{
    /// <inheritdoc />
    public async Task<ReferralResponse> Handle(
        GetReferralQuery request,
        CancellationToken cancellationToken)
    {
        return await referralService.GetAsync(
            request.ReferralId,
            request.RequesterId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}