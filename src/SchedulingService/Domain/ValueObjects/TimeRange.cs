using System.Globalization;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a time interval within one day, in the facility's local time.
///     The start is inclusive and the end is exclusive.
/// </summary>
public readonly record struct TimeRange : IValueObject
{
    /// <summary>Start of the interval (inclusive).</summary>
    public TimeOnly StartsAt { get; }

    /// <summary>End of the interval (exclusive).</summary>
    public TimeOnly EndsAt { get; }

    /// <summary>Length of the interval.</summary>
    public TimeSpan Duration => EndsAt - StartsAt;

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private TimeRange(TimeOnly startsAt, TimeOnly endsAt)
    {
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    /// <summary>
    ///     Wraps the provided values into a Value Object.
    /// </summary>
    public static TimeRange Of(TimeOnly startsAt, TimeOnly endsAt)
    {
        if (endsAt <= startsAt)
        {
            throw new SchedulingException("A time range must end after it starts and cannot span midnight.");
        }

        return new TimeRange(startsAt, endsAt);
    }

    /// <summary>
    ///     Checks whether the two ranges have any time in common.
    /// </summary>
    public bool Overlaps(TimeRange other) => StartsAt < other.EndsAt && other.StartsAt < EndsAt;

    /// <summary>
    ///     Checks whether the other range lies completely within this one.
    /// </summary>
    public bool Contains(TimeRange other) => StartsAt <= other.StartsAt && other.EndsAt <= EndsAt;

    /// <inheritdoc />
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{StartsAt:HH:mm}–{EndsAt:HH:mm}");
}