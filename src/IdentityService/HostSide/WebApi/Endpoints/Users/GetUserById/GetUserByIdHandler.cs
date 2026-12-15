using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserById;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GetUserById;

/// <summary>
///     Handles HTTP requests for <see cref="GetUserByIdEndpoint"/>.
/// </summary>
public static class GetUserByIdHandler
{
    /// <summary>
    ///     Returns a user by identifier.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid userId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(userId);
        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}
