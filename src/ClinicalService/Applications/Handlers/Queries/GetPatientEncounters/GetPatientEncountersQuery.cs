using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetPatientEncounters;

/// <summary>
///     Query to get a page of a patient's encounters.
/// </summary>
public sealed record GetPatientEncountersQuery(
    Guid PatientId,
    Guid RequesterId,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<EncounterResponse>>(PageNumber, PageSize);