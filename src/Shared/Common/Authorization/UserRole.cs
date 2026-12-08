namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Defines the roles available across the platform.
/// </summary>
public enum UserRole
{
    PlatformAdministrator,
    PlatformSupport,
    TenantOwner,
    TenantAdministrator,
    TenantManager,
    StaffMember,
    Client,
}