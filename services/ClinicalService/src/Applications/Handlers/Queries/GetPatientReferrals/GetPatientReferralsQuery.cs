using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetPatientReferrals;

/// <summary>
///     Query to get a page of a patient's referrals.
/// </summary>
public sealed record GetPatientReferralsQuery(
    Guid PatientId,
    Guid RequesterId,
    ReferralStatus? Status,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<ReferralResponse>>(PageNumber, PageSize);