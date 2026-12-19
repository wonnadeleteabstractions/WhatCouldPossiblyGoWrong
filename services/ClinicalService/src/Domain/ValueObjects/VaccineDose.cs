using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the ordinal number of a vaccine dose within a vaccination series.
/// </summary>
public readonly record struct VaccineDose : IValueObject<int>
{
    public const int MinValue = 1;
    public const int MaxValue = 20;

    /// <summary>Value.</summary>
    public int Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private VaccineDose(int value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static VaccineDose Of(int value)
    {
        if (value is < MinValue or > MaxValue)
        {
            throw new ClinicalException(
                $"Vaccine dose number must be between {MinValue} and {MaxValue}.");
        }

        return new VaccineDose(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}