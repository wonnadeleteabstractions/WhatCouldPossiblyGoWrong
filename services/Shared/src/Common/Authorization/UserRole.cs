namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Defines the roles available across the platform.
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