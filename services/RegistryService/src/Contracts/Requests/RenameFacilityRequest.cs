namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to change the official name of a facility.
/// </summary>
public sealed record RenameFacilityRequest(
    string Name);