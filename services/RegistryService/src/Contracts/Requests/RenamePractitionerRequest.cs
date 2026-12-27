namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to change the name of a practitioner.
/// </summary>
public sealed record RenamePractitionerRequest(
    string FirstName,
    string LastName);