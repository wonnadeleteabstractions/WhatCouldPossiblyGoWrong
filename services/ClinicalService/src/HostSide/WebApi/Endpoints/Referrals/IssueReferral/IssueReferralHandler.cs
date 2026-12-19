using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.IssueReferral;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.IssueReferral;

/// <summary>
///     Handles HTTP requests for <see cref="IssueReferralEndpoint"/>.
/// </summary>
public static class IssueReferralHandler
{
    /// <summary>
    ///     Issues a referral to a specialist for the patient.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] IssueReferralRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new IssueReferralCommand(
            patientId,
            userId,
            request.Speciality,
            request.Reason,
            request.ValidUntil);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}