using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetDoctorEncounters;

/// <summary>
///     Query to get a page of encounters conducted by the doctor.
/// </summary>
public sealed record GetDoctorEncountersQuery(
    Guid DoctorId,
    EncounterStatus? Status,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<EncounterResponse>>(PageNumber, PageSize);