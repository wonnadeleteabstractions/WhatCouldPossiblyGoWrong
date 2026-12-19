namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;

/// <summary>
///     Request to record the patient's blood type (e.g. "APositive").
/// </summary>
public sealed record SetBloodTypeRequest(
    string BloodType);