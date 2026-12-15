using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetCurrentSession;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.GetCurrentSession;

/// <summary>
///     Handles HTTP requests for <see cref="GetCurrentSessionEndpoint"/>.
/// </summary>
public static class GetCurrentSessionHandler
{
    /// <summary>
    ///     Returns the session the current access token belongs to.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetCurrentSessionQuery(
            currentUserSession.GetRequiredUserId(),
            currentUserSession.SessionId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}
