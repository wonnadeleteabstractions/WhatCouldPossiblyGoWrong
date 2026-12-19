using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CancelReferral;

/// <summary>
///     Command to cancel an unused referral.
/// </summary>
public sealed record CancelReferralCommand(
    Guid ReferralId,
    Guid DoctorId) : ICommand<ReferralResponse>;