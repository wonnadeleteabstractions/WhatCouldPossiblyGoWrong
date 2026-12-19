namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to set a text field of an encounter; <c>null</c> clears it.
/// </summary>
public sealed record UpdateEncounterTextRequest(
    string? Value);