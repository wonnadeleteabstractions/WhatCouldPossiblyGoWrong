namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to update the reaction of an allergy.
/// </summary>
public sealed record UpdateAllergyReactionRequest(
    string Reaction,
    bool IsCritical);