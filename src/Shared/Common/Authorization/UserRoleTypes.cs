namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

/// <summary>
///     Provides well-known role definitions used for Keycloak role provisioning and display purposes.
/// </summary>
public sealed class UserRoleTypes
{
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

    /// <summary>Clinical support access: assists doctors and works with the records of assigned patients.</summary>
    public static readonly UserRoleTypes Nurse = new()
    {
        Id = nameof(UserRole.Nurse),
        Name = "Nurse"
    };

    /// <summary>Access to prescriptions and medication dispensing.</summary>
    public static readonly UserRoleTypes Pharmacist = new()
    {
        Id = nameof(UserRole.Pharmacist),
        Name = "Pharmacist"
    };

    /// <summary>Operational access within a facility: schedules, appointments, staff and patients.</summary>
    public static readonly UserRoleTypes FacilityManager = new()
    {
        Id = nameof(UserRole.FacilityManager),
        Name = "Facility Manager"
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
