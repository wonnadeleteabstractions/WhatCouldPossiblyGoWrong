namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to employ a practitioner at a facility.
/// </summary>
public sealed record EmployPractitionerRequest(
    Guid FacilityId,
    string JobTitle,
    DateOnly StartsOn);