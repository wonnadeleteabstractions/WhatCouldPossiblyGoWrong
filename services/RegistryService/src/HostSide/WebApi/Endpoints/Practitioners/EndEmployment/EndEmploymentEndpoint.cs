using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.EndEmployment;

/// <summary>
///     Maps the endpoint: end an ongoing employment on the specified day.
/// </summary>
public sealed class EndEmploymentEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.EndEmployment, EndEmploymentHandler.Handle)
            .WithName(EndpointName.EndEmployment)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}