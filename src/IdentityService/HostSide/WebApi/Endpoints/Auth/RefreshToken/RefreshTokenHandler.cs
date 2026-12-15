using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RefreshToken;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.RefreshToken;

/// <summary>
///     Handles HTTP requests for <see cref="RefreshTokenEndpoint"/>.
/// </summary>
public static class RefreshTokenHandler
{
    /// <summary>
    ///     Renews the access and refresh tokens with a valid refresh token.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] RefreshTokenRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand(request.RefreshToken);
        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}
