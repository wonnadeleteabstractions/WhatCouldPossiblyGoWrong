using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.SuspendFacility;

/// <summary>
///     Maps the endpoint: temporarily stop a facility from operating.
/// </summary>
public sealed class SuspendFacilityEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.SuspendFacility, SuspendFacilityHandler.Handle)
            .WithName(EndpointName.SuspendFacility)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}