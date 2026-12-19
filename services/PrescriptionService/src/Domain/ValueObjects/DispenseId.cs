using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a dispense ID.
/// </summary>
public readonly record struct DispenseId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DispenseId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DispenseId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new PrescriptionException("Dispense ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}