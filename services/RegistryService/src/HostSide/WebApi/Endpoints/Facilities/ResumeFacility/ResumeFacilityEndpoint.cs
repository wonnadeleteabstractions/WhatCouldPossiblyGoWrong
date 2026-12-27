using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.ResumeFacility;

/// <summary>
///     Maps the endpoint: resume operation of a suspended facility.
/// </summary>
public sealed class ResumeFacilityEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ResumeFacility, ResumeFacilityHandler.Handle)
            .WithName(EndpointName.ResumeFacility)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}