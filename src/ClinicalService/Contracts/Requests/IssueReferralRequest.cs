namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to issue a referral to a specialist.
/// </summary>
public sealed record IssueReferralRequest(
    string Speciality,
    string Reason,
    DateTimeOffset ValidUntil);