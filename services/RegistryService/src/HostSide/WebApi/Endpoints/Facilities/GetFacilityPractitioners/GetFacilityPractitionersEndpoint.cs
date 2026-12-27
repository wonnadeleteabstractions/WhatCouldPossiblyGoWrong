using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.GetFacilityPractitioners;

/// <summary>
///     Maps the endpoint: get a page of practitioners employed at a facility on the specified day (today by default).
/// </summary>
public sealed class GetFacilityPractitionersEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetFacilityPractitioners, GetFacilityPractitionersHandler.Handle)
            .WithName(EndpointName.GetFacilityPractitioners)
            .WithTags(EndpointTag.Facilities)
            .Produces<PagedResponse<PractitionerResponse>>()
            .RequireAuthorization();
    }
}