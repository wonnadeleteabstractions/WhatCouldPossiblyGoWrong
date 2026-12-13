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
            UserRole.PlatformAdministrator => UserRoleTypes.PlatformAdministrator,
            UserRole.PlatformSupport => UserRoleTypes.PlatformSupport,
            UserRole.TenantOwner => UserRoleTypes.TenantOwner,
            UserRole.TenantAdministrator => UserRoleTypes.TenantAdministrator,
            UserRole.TenantManager => UserRoleTypes.TenantManager,
            UserRole.StaffMember => UserRoleTypes.StaffMember,
            UserRole.Client => UserRoleTypes.Client,
            _ => new UserRoleTypes { Id = role.ToString(), Name = role.ToString() }
        };
}