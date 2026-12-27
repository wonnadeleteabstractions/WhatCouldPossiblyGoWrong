namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to change the contact details of a facility.
/// </summary>
public sealed record ChangeFacilityContactsRequest(
    string PhoneNumber,
    string? Email);