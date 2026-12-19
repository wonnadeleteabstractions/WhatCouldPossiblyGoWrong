using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkEncounterAsEnteredInError;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.MarkEncounterAsEnteredInError;

/// <summary>
///     Handles HTTP requests for <see cref="MarkEncounterAsEnteredInErrorEndpoint"/>.
/// </summary>
public static class MarkEncounterAsEnteredInErrorHandler
{
    /// <summary>
    ///     Marks the encounter as created by mistake.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new MarkEncounterAsEnteredInErrorCommand(
            encounterId,
            userId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}