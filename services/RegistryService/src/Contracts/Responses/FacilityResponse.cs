namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;

/// <summary>
///     Represents a facility response.
/// </summary>
public sealed record FacilityResponse(
    Guid Id,
    string Name,
    string Type,
    string LicenseNumber,
    AddressResponse Address,
    string PhoneNumber,
    string? Email,
    string Status,
    bool IsOperating,
    DateTimeOffset RegisteredAt,
    DateTimeOffset? ClosedAt);