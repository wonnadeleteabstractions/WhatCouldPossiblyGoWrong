using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing an appointment ID.
/// </summary>
public readonly record struct AppointmentId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private AppointmentId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static AppointmentId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new SchedulingException("Appointment ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}