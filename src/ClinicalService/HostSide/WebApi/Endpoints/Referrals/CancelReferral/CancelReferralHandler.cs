using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CancelReferral;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.CancelReferral;

/// <summary>
///     Handles HTTP requests for <see cref="CancelReferralEndpoint"/>.
/// </summary>
public static class CancelReferralHandler
{
    /// <summary>
    ///     Cancels an unused referral issued by the current doctor.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid referralId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new CancelReferralCommand(
            referralId,
            userId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}