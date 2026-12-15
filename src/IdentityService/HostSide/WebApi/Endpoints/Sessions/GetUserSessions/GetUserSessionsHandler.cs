using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserSessions;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.GetUserSessions;

/// <summary>
///     Handles HTTP requests for <see cref="GetUserSessionsEndpoint"/>.
/// </summary>
public static class GetUserSessionsHandler
{
    /// <summary>
    ///     Returns the active sessions of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetUserSessionsQuery(
            currentUserSession.GetRequiredUserId(),
            currentUserSession.SessionId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}
