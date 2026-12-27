namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to add a medical speciality to a doctor.
/// </summary>
public sealed record AddSpecialityRequest(
    string Speciality);