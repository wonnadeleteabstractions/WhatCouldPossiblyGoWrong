using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the ID of a referral the appointment is booked with.
/// </summary>
public readonly record struct ReferralId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReferralId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ReferralId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new SchedulingException("Referral ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}