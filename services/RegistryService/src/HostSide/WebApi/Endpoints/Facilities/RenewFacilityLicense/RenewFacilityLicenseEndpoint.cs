using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RenewFacilityLicense;

/// <summary>
///     Maps the endpoint: replace the license a facility operates under.
/// </summary>
public sealed class RenewFacilityLicenseEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.RenewFacilityLicense, RenewFacilityLicenseHandler.Handle)
            .WithName(EndpointName.RenewFacilityLicense)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}