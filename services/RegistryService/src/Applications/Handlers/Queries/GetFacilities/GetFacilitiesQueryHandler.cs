using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilities;

/// <summary>
///     Handles <see cref="GetFacilitiesQuery"/>.
/// </summary>
public sealed class GetFacilitiesQueryHandler(
    IFacilityService facilityService) : IQueryHandler<GetFacilitiesQuery, PagedResponse<FacilityResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<FacilityResponse>> Handle(
        GetFacilitiesQuery request,
        CancellationToken cancellationToken)
    {
        return await facilityService.GetPageAsync(
            request.Type,
            request.Status,
            request.City,
            request.Search,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}