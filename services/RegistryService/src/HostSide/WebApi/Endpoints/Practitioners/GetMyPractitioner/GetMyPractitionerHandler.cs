using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetMyPractitioner;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetMyPractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="GetMyPractitionerEndpoint"/>.
/// </summary>
public static class GetMyPractitionerHandler
{
    /// <summary>
    ///     Get the practitioner profile of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetMyPractitionerQuery(
            userId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}