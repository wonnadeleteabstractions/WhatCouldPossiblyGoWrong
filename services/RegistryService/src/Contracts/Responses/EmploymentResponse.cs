namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;

/// <summary>
///     Represents an employment response.
/// </summary>
public sealed record EmploymentResponse(
    Guid Id,
    Guid FacilityId,
    string JobTitle,
    DateOnly StartsOn,
    DateOnly? EndsOn,
    bool IsOngoing);