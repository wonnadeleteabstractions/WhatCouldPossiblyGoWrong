namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;

/// <summary>
///     Represents a practitioner response.
/// </summary>
public sealed record PractitionerResponse(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string FullName,
    string Profession,
    string LicenseNumber,
    IReadOnlyList<string> Specialities,
    bool IsActive,
    DateTimeOffset RegisteredAt,
    IReadOnlyList<EmploymentResponse> Employments);