using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetPatientReferrals;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.GetPatientReferrals;

/// <summary>
///     Handles HTTP requests for <see cref="GetPatientReferralsEndpoint"/>.
/// </summary>
public static class GetPatientReferralsHandler
{
    /// <summary>
    ///     Returns a page of the patient's referrals, newest first.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromQuery] ReferralStatus? status,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetPatientReferralsQuery(
            patientId,
            userId,
            status,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}