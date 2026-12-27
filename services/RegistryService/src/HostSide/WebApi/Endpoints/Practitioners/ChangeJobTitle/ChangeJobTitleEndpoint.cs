using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.ChangeJobTitle;

/// <summary>
///     Maps the endpoint: change the position held in an ongoing employment.
/// </summary>
public sealed class ChangeJobTitleEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.ChangeJobTitle, ChangeJobTitleHandler.Handle)
            .WithName(EndpointName.ChangeJobTitle)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}