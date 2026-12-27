using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilityPractitioners;

/// <summary>
///     Query to get a page of practitioners employed at a facility on the specified day (today by default).
/// </summary>
public sealed record GetFacilityPractitionersQuery(
    Guid FacilityId,
    DateOnly? Date,
    Profession? Profession,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<PractitionerResponse>>(PageNumber, PageSize);