using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetEncounter;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.GetEncounter;

/// <summary>
///     Handles HTTP requests for <see cref="GetEncounterEndpoint"/>.
/// </summary>
public static class GetEncounterHandler
{
    /// <summary>
    ///     Returns an encounter.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetEncounterQuery(
            encounterId,
            userId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}