namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to add a facility to the registry (Type e.g. "Clinic").
/// </summary>
public sealed record RegisterFacilityRequest(
    string Name,
    string Type,
    string LicenseNumber,
    AddressRequest Address,
    string PhoneNumber,
    string? Email);