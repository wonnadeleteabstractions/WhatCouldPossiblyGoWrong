using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ChangeEmail;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.ChangeEmail;

/// <summary>
///     Handles HTTP requests for <see cref="ChangeEmailEndpoint"/>.
/// </summary>
public static class ChangeEmailHandler
{
    /// <summary>
    ///     Changes the email address of the current user.
    /// </summary>
    /// <remarks>
    ///     Only the user is returned: the verification link must reach the user by email only,
    ///     otherwise the new address could be confirmed without owning it.
    /// </remarks>
    public static async Task<IResult> Handle(
        [FromBody] ChangeEmailRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ChangeEmailCommand(
            currentUserSession.GetRequiredUserId(),
            request.NewEmail);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response.User);
    }
}
