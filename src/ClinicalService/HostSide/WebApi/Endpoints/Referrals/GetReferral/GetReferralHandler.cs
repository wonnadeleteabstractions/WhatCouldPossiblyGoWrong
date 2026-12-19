using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetReferral;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.GetReferral;

/// <summary>
///     Handles HTTP requests for <see cref="GetReferralEndpoint"/>.
/// </summary>
public static class GetReferralHandler
{
    /// <summary>
    ///     Returns a referral.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid referralId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetReferralQuery(
            referralId,
            userId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}