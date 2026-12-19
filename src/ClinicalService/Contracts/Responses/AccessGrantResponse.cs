namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

/// <summary>
///     Represents a medical card access grant response.
/// </summary>
public sealed record AccessGrantResponse(
    Guid Id,
    Guid DoctorId,
    string Basis,
    string? Reason,
    DateTimeOffset GrantedAt,
    DateTimeOffset ExpiresAt,
    DateTimeOffset? RevokedAt,
    bool IsActive);
