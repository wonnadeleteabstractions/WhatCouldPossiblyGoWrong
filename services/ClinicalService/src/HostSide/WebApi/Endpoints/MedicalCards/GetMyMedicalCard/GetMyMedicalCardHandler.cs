using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetMedicalCard;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GetMyMedicalCard;

/// <summary>
///     Handles HTTP requests for <see cref="GetMyMedicalCardEndpoint"/>.
/// </summary>
public static class GetMyMedicalCardHandler
{
    /// <summary>
    ///     Returns the medical card of the current user, with access grants.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetMedicalCardQuery(
            userId,
            userId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}