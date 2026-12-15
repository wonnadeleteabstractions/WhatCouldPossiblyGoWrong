using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ConfirmEmailCommand;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.ConfirmEmail;

/// <summary>
///     Handles HTTP requests for <see cref="ConfirmEmailEndpoint"/>.
/// </summary>
public static class ConfirmEmailHandler
{
    /// <summary>
    ///     Confirms a user's email address with the token from the verification link.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] ConfirmEmailRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmEmailCommand(request.Token);
        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}
