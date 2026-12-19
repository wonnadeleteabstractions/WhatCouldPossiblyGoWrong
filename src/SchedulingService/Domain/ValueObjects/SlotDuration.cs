using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the length of a single schedule slot.
/// </summary>
public readonly record struct SlotDuration : IValueObject<TimeSpan>
{
    public const int MinMinutes = 5;
    public const int MaxMinutes = 240;
    public const int MinutesStep = 5;

    /// <summary>Value.</summary>
    public TimeSpan Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private SlotDuration(TimeSpan value) => Value = value;

    /// <summary>
    ///     Wraps the provided number of minutes into a Value Object.
    /// </summary>
    public static SlotDuration OfMinutes(int minutes)
    {
        if (minutes is < MinMinutes or > MaxMinutes)
        {
            throw new SchedulingException(
                $"Slot duration must be between {MinMinutes} and {MaxMinutes} minutes.");
        }

        if (minutes % MinutesStep != 0)
        {
            throw new SchedulingException($"Slot duration must be a multiple of {MinutesStep} minutes.");
        }

        return new SlotDuration(TimeSpan.FromMinutes(minutes));
    }

    /// <inheritdoc />
    public override string ToString() => $"{(int)Value.TotalMinutes} min";
}