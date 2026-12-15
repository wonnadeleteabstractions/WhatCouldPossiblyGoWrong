using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RegisterUser;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.RegisterUser;

/// <summary>
///     Handles HTTP requests for <see cref="RegisterUserEndpoint"/>.
/// </summary>
public static class RegisterUserHandler
{
    /// <summary>
    ///     Registers a new user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] RegisterUserRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Sex,
            request.BirthDate,
            request.IsSubscribedToNotifications);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}
