namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to grant a doctor access to the medical card.
/// </summary>
public sealed record GrantAccessRequest(
    Guid DoctorId,
    DateTimeOffset ExpiresAt);