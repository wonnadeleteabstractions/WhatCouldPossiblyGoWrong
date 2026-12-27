namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to replace a license number, e.g. after renewal.
/// </summary>
public sealed record RenewLicenseRequest(
    string LicenseNumber);