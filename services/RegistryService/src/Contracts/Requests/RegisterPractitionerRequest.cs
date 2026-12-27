namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to add a practitioner to the registry (Profession e.g. "Doctor").
/// </summary>
public sealed record RegisterPractitionerRequest(
    Guid UserId,
    string FirstName,
    string LastName,
    string Profession,
    string LicenseNumber,
    IReadOnlyCollection<string>? Specialities);