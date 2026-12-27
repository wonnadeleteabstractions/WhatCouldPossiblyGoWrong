using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioners;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetPractitioners;

/// <summary>
///     Handles HTTP requests for <see cref="GetPractitionersEndpoint"/>.
/// </summary>
public static class GetPractitionersHandler
{
    /// <summary>
    ///     Get a page of practitioners ordered by name.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromQuery] Profession? profession,
        [FromQuery] string? speciality,
        [FromQuery] Guid? facilityId,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetPractitionersQuery(
            profession,
            speciality,
            facilityId,
            isActive,
            search,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}