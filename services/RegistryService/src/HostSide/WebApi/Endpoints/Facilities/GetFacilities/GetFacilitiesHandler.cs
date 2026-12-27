using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilities;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacilities;

/// <summary>
///     Handles HTTP requests for <see cref="GetFacilitiesEndpoint"/>.
/// </summary>
public static class GetFacilitiesHandler
{
    /// <summary>
    ///     Get a page of facilities ordered by name.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromQuery] FacilityType? type,
        [FromQuery] FacilityStatus? status,
        [FromQuery] string? city,
        [FromQuery] string? search,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetFacilitiesQuery(
            type,
            status,
            city,
            search,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}