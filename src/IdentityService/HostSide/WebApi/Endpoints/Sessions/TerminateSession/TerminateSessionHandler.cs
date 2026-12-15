using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateSession;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.TerminateSession;

/// <summary>
///     Handles HTTP requests for <see cref="TerminateSessionEndpoint"/>.
/// </summary>
public static class TerminateSessionHandler
{
    /// <summary>
    ///     Terminates a session of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] string sessionId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new TerminateSessionCommand(
            currentUserSession.GetRequiredUserId(),
            sessionId);
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}
