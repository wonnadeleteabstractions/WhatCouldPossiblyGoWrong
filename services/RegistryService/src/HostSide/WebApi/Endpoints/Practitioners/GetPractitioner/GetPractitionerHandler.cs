using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioner;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetPractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="GetPractitionerEndpoint"/>.
/// </summary>
public static class GetPractitionerHandler
{
    /// <summary>
    ///     Get a practitioner.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetPractitionerQuery(
            practitionerId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}