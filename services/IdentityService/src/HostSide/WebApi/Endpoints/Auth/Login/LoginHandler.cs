using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.Login;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.Login;

/// <summary>
///     Handles HTTP requests for <see cref="LoginEndpoint"/>.
/// </summary>
public static class LoginHandler
{
    /// <summary>
    ///     Authenticates a user and returns an access and refresh token pair.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] LoginRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password,
            currentUserSession.IpAddress,
            currentUserSession.UserAgent);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}
