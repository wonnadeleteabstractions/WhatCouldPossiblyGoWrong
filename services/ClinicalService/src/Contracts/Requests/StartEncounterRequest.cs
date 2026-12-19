namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to start an encounter with a referral.
/// </summary>
public sealed record StartEncounterRequest(
    Guid PatientId,
    Guid FacilityId,
    Guid ReferralId);