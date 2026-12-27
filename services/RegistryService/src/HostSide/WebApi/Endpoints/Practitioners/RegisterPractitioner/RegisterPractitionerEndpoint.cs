using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RegisterPractitioner;

/// <summary>
///     Maps the endpoint: add a practitioner to the registry.
/// </summary>
public sealed class RegisterPractitionerEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RegisterPractitioner, RegisterPractitionerHandler.Handle)
            .WithName(EndpointName.RegisterPractitioner)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}