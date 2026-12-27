using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetPractitioner;

/// <summary>
///     Maps the endpoint: get a practitioner.
/// </summary>
public sealed class GetPractitionerEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetPractitioner, GetPractitionerHandler.Handle)
            .WithName(EndpointName.GetPractitioner)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}