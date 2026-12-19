using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RevokeAccess;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RevokeAccess;

/// <summary>
///     Handles HTTP requests for <see cref="RevokeAccessEndpoint"/>.
/// </summary>
public static class RevokeAccessHandler
{
    /// <summary>
    ///     Revokes an access grant to the current user's medical card.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid accessGrantId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RevokeAccessCommand(
            userId,
            accessGrantId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}