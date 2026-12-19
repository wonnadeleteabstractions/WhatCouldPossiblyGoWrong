using System.Globalization;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the calendar period of an employment.
///     An open period (without an end date) means the employment is ongoing.
/// </summary>
public sealed record EmploymentPeriod : IValueObject
{
    /// <summary>First working day.</summary>
    public DateOnly StartsOn { get; }

    /// <summary>Last working day; <c>null</c> while the employment is ongoing.</summary>
    public DateOnly? EndsOn { get; }

    /// <summary>Indicates whether the period has no end date.</summary>
    public bool IsOpen => !EndsOn.HasValue;

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private EmploymentPeriod(DateOnly startsOn, DateOnly? endsOn)
    {
        StartsOn = startsOn;
        EndsOn = endsOn;
    }

    /// <summary>
    ///     Wraps the provided values into a Value Object.
    /// </summary>
    public static EmploymentPeriod Of(DateOnly startsOn, DateOnly? endsOn = null)
    {
        if (startsOn == default)
        {
            throw new RegistryException("Employment start date cannot be empty.");
        }

        if (endsOn.HasValue && endsOn.Value < startsOn)
        {
            throw new RegistryException("Employment cannot end before it starts.");
        }

        return new EmploymentPeriod(startsOn, endsOn);
    }

    /// <summary>
    ///     Returns a closed period ending on the specified day.
    /// </summary>
    public EmploymentPeriod EndOn(DateOnly endsOn) => Of(StartsOn, endsOn);

    /// <summary>
    ///     Checks whether the specified day falls within the period.
    /// </summary>
    public bool Contains(DateOnly date) =>
        date >= StartsOn && (!EndsOn.HasValue || date <= EndsOn.Value);

    /// <summary>
    ///     Checks whether the two periods have at least one day in common.
    /// </summary>
    public bool Overlaps(EmploymentPeriod other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var thisEnd = EndsOn ?? DateOnly.MaxValue;
        var otherEnd = other.EndsOn ?? DateOnly.MaxValue;

        return StartsOn <= otherEnd && other.StartsOn <= thisEnd;
    }

    /// <inheritdoc />
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{StartsOn:O} – {(EndsOn.HasValue ? EndsOn.Value.ToString("O", CultureInfo.InvariantCulture) : "present")}");
}