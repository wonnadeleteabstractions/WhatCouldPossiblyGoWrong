namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Extension methods for mapping <see cref="UserRole"/> enum values
///     to their corresponding <see cref="UserRoleTypes"/>.
/// </summary>
public static class UserRoleMapper
{
    /// <summary>
    ///     Converts a <see cref="UserRole"/> to its <see cref="UserRoleTypes"/> representation.
    /// </summary>
    public static UserRoleTypes ToDefinition(this UserRole role) =>
        role switch
        {
            UserRole.Patient => UserRoleTypes.Patient,
            UserRole.Doctor => UserRoleTypes.Doctor,
            UserRole.Nurse => UserRoleTypes.Nurse,
            UserRole.Pharmacist => UserRoleTypes.Pharmacist,
            UserRole.FacilityManager => UserRoleTypes.FacilityManager,
            UserRole.PlatformSupport => UserRoleTypes.PlatformSupport,
            UserRole.PlatformAdministrator => UserRoleTypes.PlatformAdministrator,
            _ => new UserRoleTypes { Id = role.ToString(), Name = role.ToString() }
        };
}