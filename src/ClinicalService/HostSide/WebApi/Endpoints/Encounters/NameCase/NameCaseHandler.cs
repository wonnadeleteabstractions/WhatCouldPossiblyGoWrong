using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.NameCase;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.NameCase;

/// <summary>
///     Handles HTTP requests for <see cref="NameCaseEndpoint"/>.
/// </summary>
public static class NameCaseHandler
{
    /// <summary>
    ///     Names the clinical case.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromBody] UpdateEncounterTextRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new NameCaseCommand(
            encounterId,
            userId,
            request.Value);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}