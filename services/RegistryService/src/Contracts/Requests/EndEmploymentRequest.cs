namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to end an employment on the specified day.
/// </summary>
public sealed record EndEmploymentRequest(
    DateOnly EndsOn);