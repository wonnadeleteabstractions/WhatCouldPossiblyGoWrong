using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.FinishEncounter;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.FinishEncounter;

/// <summary>
///     Handles HTTP requests for <see cref="FinishEncounterEndpoint"/>.
/// </summary>
public static class FinishEncounterHandler
{
    /// <summary>
    ///     Finishes the encounter and locks it for editing. Requires a primary diagnosis.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new FinishEncounterCommand(
            encounterId,
            userId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}