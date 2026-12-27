using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacility;

/// <summary>
///     Maps the endpoint: get a facility.
/// </summary>
public sealed class GetFacilityEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetFacility, GetFacilityHandler.Handle)
            .WithName(EndpointName.GetFacility)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}