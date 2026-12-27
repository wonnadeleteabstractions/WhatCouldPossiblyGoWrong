using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioners;

/// <summary>
///     Query to get a page of practitioners ordered by name.
/// </summary>
public sealed record GetPractitionersQuery(
    Profession? Profession,
    string? Speciality,
    Guid? FacilityId,
    bool? IsActive,
    string? Search,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<PractitionerResponse>>(PageNumber, PageSize);