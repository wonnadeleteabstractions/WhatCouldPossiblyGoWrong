namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Provides well-known role definitions used for Keycloak role provisioning and display purposes.
/// </summary>
public sealed class UserRoleTypes
{
    /// <summary>Registered user without a medical record yet.</summary>
    public static readonly UserRoleTypes Client = new()
    {
        Id = nameof(UserRole.Client),
        Name = "Client"
    };

    /// <summary>Access to the patient's own appointments, medical records and payments.</summary>
    public static readonly UserRoleTypes Patient = new()
    {
        Id = nameof(UserRole.Patient),
        Name = "Patient"
    };

    /// <summary>Access to the doctor's own schedule, appointments and the records of assigned patients.</summary>
    public static readonly UserRoleTypes Doctor = new()
    {
        Id = nameof(UserRole.Doctor),
        Name = "Doctor"
    };

    /// <summary>Operational access: schedules, appointments, doctors and patients.</summary>
    public static readonly UserRoleTypes Manager = new()
    {
        Id = nameof(UserRole.Manager),
        Name = "Manager"
    };

    /// <summary>Read-only access to platform data for customer support purposes.</summary>
    public static readonly UserRoleTypes PlatformSupport = new()
    {
        Id = nameof(UserRole.PlatformSupport),
        Name = "Platform Support"
    };

    /// <summary>Full administrative access to the entire platform.</summary>
    public static readonly UserRoleTypes PlatformAdministrator = new()
    {
        Id = nameof(UserRole.PlatformAdministrator),
        Name = "Platform Administrator"
    };

    /// <summary>
    ///     Keycloak role name used as the role identifier during provisioning and JWT claim mapping.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>Human-readable display name shown in the admin UI and audit logs.</summary>
    public string? Name { get; set; }

    /// <inheritdoc />
    public override string ToString() => Name ?? Id ?? base.ToString()!;
}
