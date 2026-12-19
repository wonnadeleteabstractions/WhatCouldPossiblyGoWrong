namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to take emergency access to a medical card.
/// </summary>
public sealed record GrantEmergencyAccessRequest(
    string Reason);