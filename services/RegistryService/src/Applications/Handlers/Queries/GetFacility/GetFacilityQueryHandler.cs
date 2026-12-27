using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacility;

/// <summary>
///     Handles <see cref="GetFacilityQuery"/>.
/// </summary>
public sealed class GetFacilityQueryHandler(
    IFacilityService facilityService) : IQueryHandler<GetFacilityQuery, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        GetFacilityQuery request,
        CancellationToken cancellationToken)
    {
        return await facilityService.GetAsync(
            request.FacilityId,
            cancellationToken);
    }
}