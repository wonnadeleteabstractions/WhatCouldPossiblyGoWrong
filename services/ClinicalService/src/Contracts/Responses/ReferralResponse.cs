namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a referral response.
/// </summary>
public sealed record ReferralResponse(
    Guid Id,
    Guid PatientId,
    Guid IssuedByDoctorId,
    string Speciality,
    string Reason,
    string Status,
    bool IsExpired,
    DateTimeOffset IssuedAt,
    DateTimeOffset ValidUntil,
    Guid? UsedInEncounterId,
    DateTimeOffset? UsedAt);
