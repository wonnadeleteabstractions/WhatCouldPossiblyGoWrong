using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RemoveSpeciality;

/// <summary>
///     Maps the endpoint: remove a medical speciality from a practitioner.
/// </summary>
public sealed class RemoveSpecialityEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(Routes.RemoveSpeciality, RemoveSpecialityHandler.Handle)
            .WithName(EndpointName.RemoveSpeciality)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PractitionerResponse>()
            .RequireAuthorization();
    }
}