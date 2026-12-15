using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateOtherSessions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.TerminateOtherSessions;

/// <summary>
///     Handles HTTP requests for <see cref="TerminateOtherSessionsEndpoint"/>.
/// </summary>
public static class TerminateOtherSessionsHandler
{
    /// <summary>
    ///     Terminates all sessions of the current user except the current one.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new TerminateOtherSessionsCommand(
            currentUserSession.GetRequiredUserId(),
            currentUserSession.SessionId);

        var count = await sender.Send(command, cancellationToken);

        return Results.Ok(new TerminatedSessionsResponse(count));
    }
}
