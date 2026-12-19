using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.Entities;

/// <summary>
///     Represents a practitioner's employment at a facility.
/// </summary>
public sealed class Employment
{
    /// <summary>Unique identifier of the employment record.</summary>
    public EmploymentId Id { get; }

    /// <summary>Identifier of the facility the practitioner works at.</summary>
    public FacilityId FacilityId { get; }

    /// <summary>Position the practitioner holds at the facility.</summary>
    public JobTitle JobTitle { get; private set; }

    /// <summary>Period of the employment.</summary>
    public EmploymentPeriod Period { get; private set; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Employment()
    {
        Period = null!;
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Employment(
        EmploymentId id,
        FacilityId facilityId,
        JobTitle jobTitle,
        EmploymentPeriod period)
    {
        Id = id;
        FacilityId = facilityId;
        JobTitle = jobTitle;
        Period = period;
    }

    /// <summary>
    ///     Creates a new employment record.
    /// </summary>
    internal static Employment Create(
        EmploymentId id,
        FacilityId facilityId,
        JobTitle jobTitle,
        EmploymentPeriod period) =>
        new(id, facilityId, jobTitle, period);

    /// <summary>
    ///     Checks whether the practitioner works at the facility on the specified day.
    /// </summary>
    public bool IsActiveOn(DateOnly date) => Period.Contains(date);

    /// <summary>
    ///     Changes the position held at the facility.
    /// </summary>
    internal void ChangeJobTitle(JobTitle jobTitle)
    {
        if (!Period.IsOpen)
        {
            throw new RegistryException("A finished employment can no longer be changed.");
        }

        JobTitle = jobTitle;
    }

    /// <summary>
    ///     Ends the employment on the specified day.
    /// </summary>
    internal void End(DateOnly endsOn)
    {
        if (!Period.IsOpen)
        {
            throw new RegistryException("This employment has already ended.");
        }

        Period = Period.EndOn(endsOn);
    }
}