using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands;

/// <summary>
///     Roles that come from a profession in the practitioner registry.
/// </summary>
public static class PractitionerRoles
{
    private static readonly HashSet<string> Names =
    [
        nameof(UserRole.Doctor),
        nameof(UserRole.Nurse),
        nameof(UserRole.Pharmacist)
    ];

    public static bool Contains(UserRole role) => Names.Contains(role.ToString());

    public static bool Contains(string role) => Names.Contains(role);
}