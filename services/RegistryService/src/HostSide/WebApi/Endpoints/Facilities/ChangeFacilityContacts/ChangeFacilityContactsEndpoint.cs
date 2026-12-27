using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.ChangeFacilityContacts;

/// <summary>
///     Maps the endpoint: change the contact details of a facility.
/// </summary>
public sealed class ChangeFacilityContactsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.ChangeFacilityContacts, ChangeFacilityContactsHandler.Handle)
            .WithName(EndpointName.ChangeFacilityContacts)
            .WithTags(EndpointTag.Facilities)
            .Produces<FacilityResponse>()
            .RequireAuthorization();
    }
}