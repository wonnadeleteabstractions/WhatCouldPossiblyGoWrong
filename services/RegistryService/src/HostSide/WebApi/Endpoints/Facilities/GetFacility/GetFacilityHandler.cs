using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacility;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacility;

/// <summary>
///     Handles HTTP requests for <see cref="GetFacilityEndpoint"/>.
/// </summary>
public static class GetFacilityHandler
{
    /// <summary>
    ///     Get a facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetFacilityQuery(
            facilityId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}