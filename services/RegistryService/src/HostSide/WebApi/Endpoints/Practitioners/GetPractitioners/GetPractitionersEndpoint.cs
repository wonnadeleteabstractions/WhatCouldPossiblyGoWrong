using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.GetPractitioners;

/// <summary>
///     Maps the endpoint: get a page of practitioners ordered by name.
/// </summary>
public sealed class GetPractitionersEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetPractitioners, GetPractitionersHandler.Handle)
            .WithName(EndpointName.GetPractitioners)
            .WithTags(EndpointTag.Practitioners)
            .Produces<PagedResponse<PractitionerResponse>>()
            .RequireAuthorization();
    }
}