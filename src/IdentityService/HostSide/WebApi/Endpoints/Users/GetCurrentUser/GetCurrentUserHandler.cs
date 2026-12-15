using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserById;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GetCurrentUser;

/// <summary>
///     Handles HTTP requests for <see cref="GetCurrentUserEndpoint"/>.
/// </summary>
public static class GetCurrentUserHandler
{
    /// <summary>
    ///     Returns the profile of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(currentUserSession.GetRequiredUserId());
        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}
