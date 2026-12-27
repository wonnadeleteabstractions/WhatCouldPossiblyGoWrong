namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;

/// <summary>
///     Represents a postal address response.
/// </summary>
public sealed record AddressResponse(
    string Region,
    string City,
    string Street,
    string Building,
    string? Room,
    string PostalCode,
    string FullAddress);