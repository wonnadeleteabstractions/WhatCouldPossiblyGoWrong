using System.Globalization;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a number of medication packages prescribed or dispensed.
/// </summary>
public readonly record struct Quantity : IValueObject<int>
{
    public const int MinValue = 1;
    public const int MaxValue = 1000;

    /// <summary>Value.</summary>
    public int Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Quantity(int value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Quantity Of(int value)
    {
        if (value is < MinValue or > MaxValue)
        {
            throw new PrescriptionException(
                $"Quantity must be between {MinValue} and {MaxValue}.");
        }

        return new Quantity(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}