using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilityPractitioners;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacilityPractitioners;

/// <summary>
///     Handles HTTP requests for <see cref="GetFacilityPractitionersEndpoint"/>.
/// </summary>
public static class GetFacilityPractitionersHandler
{
    /// <summary>
    ///     Get a page of practitioners employed at a facility on the specified day (today by default).
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromQuery] DateOnly? date,
        [FromQuery] Profession? profession,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetFacilityPractitionersQuery(
            facilityId,
            date,
            profession,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}