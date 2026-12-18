namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Defines the roles available across the platform, ordered from the least to the most privileged.
/// </summary>
public enum UserRole
{
    Patient,
    Doctor,
    Nurse,
    Pharmacist,
    FacilityManager,
    PlatformSupport,
    PlatformAdministrator,
}
