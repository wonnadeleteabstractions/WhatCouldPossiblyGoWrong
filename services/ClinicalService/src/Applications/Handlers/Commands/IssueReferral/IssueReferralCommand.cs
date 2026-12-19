using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.IssueReferral;

/// <summary>
///     Command to issue a referral to a specialist.
/// </summary>
public sealed record IssueReferralCommand(
    Guid PatientId,
    Guid DoctorId,
    string Speciality,
    string Reason,
    DateTimeOffset ValidUntil) : ICommand<ReferralResponse>;