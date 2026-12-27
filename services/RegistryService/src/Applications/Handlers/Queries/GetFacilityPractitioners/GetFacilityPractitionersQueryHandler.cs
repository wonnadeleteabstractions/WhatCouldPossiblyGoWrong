using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilityPractitioners;

/// <summary>
///     Handles <see cref="GetFacilityPractitionersQuery"/>.
/// </summary>
public sealed class GetFacilityPractitionersQueryHandler(
    IPractitionerService practitionerService,
    TimeProvider timeProvider) : IQueryHandler<GetFacilityPractitionersQuery, PagedResponse<PractitionerResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<PractitionerResponse>> Handle(
        GetFacilityPractitionersQuery request,
        CancellationToken cancellationToken)
    {
        return await practitionerService.GetPageAsync(
            request.Profession,
            null,
            request.FacilityId,
            null,
            null,
            request.Date ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}