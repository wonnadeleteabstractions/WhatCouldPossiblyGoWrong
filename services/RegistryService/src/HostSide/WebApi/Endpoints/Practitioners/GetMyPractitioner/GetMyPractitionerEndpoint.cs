using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetMyPractitioner;

/// <summary>
///     Maps the endpoint: get the practitioner profile of the current user.
/// </summary>
public sealed class GetMyPractitionerEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetMyPractitioner, GetMyPractitionerHandler.Handle)
            .WithName(EndpointName.GetMyPractitioner)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}