using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacilities;

/// <summary>
///     Maps the endpoint: get a page of facilities ordered by name.
/// </summary>
public sealed class GetFacilitiesEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetFacilities, GetFacilitiesHandler.Handle)
            .WithName(EndpointName.GetFacilities)
            .WithTags(EndpointTag.Facilities)
            .Produces<PagedResponse<FacilityResponse>>()
            .RequireAuthorization();
    }
}