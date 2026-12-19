using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetReferral;

/// <summary>
///     Query to get a referral.
/// </summary>
public sealed record GetReferralQuery(
    Guid ReferralId,
    Guid RequesterId) : IQuery<ReferralResponse>;