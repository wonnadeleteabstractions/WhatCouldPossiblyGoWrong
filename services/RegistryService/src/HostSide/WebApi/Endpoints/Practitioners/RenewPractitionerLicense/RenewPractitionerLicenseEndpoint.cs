using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RenewPractitionerLicense;

/// <summary>
///     Maps the endpoint: replace the professional license of a practitioner.
/// </summary>
public sealed class RenewPractitionerLicenseEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.RenewPractitionerLicense, RenewPractitionerLicenseHandler.Handle)
            .WithName(EndpointName.RenewPractitionerLicense)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}