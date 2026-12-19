using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.GenerateEmailVerificationLink;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GenerateEmailVerificationLink;

/// <summary>
///     Handles HTTP requests for <see cref="GenerateEmailVerificationLinkEndpoint"/>.
/// </summary>
public static class GenerateEmailVerificationLinkHandler
{
    /// <summary>
    ///     Sends a new email verification link to the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new GenerateEmailVerificationLinkCommand(currentUserSession.GetRequiredUserId());
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}
