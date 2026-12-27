using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilities;

/// <summary>
///     Query to get a page of facilities ordered by name.
/// </summary>
public sealed record GetFacilitiesQuery(
    FacilityType? Type,
    FacilityStatus? Status,
    string? City,
    string? Search,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<FacilityResponse>>(PageNumber, PageSize);