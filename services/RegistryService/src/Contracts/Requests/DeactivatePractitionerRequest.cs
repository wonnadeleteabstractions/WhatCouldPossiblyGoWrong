namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to deactivate a practitioner; ongoing employments end on EndsOn (today by default).
/// </summary>
public sealed record DeactivatePractitionerRequest(
    DateOnly? EndsOn);