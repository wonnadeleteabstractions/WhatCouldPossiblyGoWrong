using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioners;

/// <summary>
///     Handles <see cref="GetPractitionersQuery"/>.
/// </summary>
public sealed class GetPractitionersQueryHandler(
    IPractitionerService practitionerService,
    TimeProvider timeProvider) : IQueryHandler<GetPractitionersQuery, PagedResponse<PractitionerResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<PractitionerResponse>> Handle(
        GetPractitionersQuery request,
        CancellationToken cancellationToken)
    {
        return await practitionerService.GetPageAsync(
            request.Profession,
            request.Speciality,
            request.FacilityId,
            request.IsActive,
            request.Search,
            DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}