using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RegisterFacility;

/// <summary>
///     Maps the endpoint: add a facility to the registry.
/// </summary>
public sealed class RegisterFacilityEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RegisterFacility, RegisterFacilityHandler.Handle)
            .WithName(EndpointName.RegisterFacility)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}