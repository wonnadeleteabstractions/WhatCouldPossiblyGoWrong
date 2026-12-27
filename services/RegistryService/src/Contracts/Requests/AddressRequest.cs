namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Postal address of a facility.
/// </summary>
public sealed record AddressRequest(
    string Region,
    string City,
    string Street,
    string Building,
    string PostalCode,
    string? Room);