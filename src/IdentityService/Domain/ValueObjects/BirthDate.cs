using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user's date of birth.
/// </summary>
public readonly record struct BirthDate
    : IComparable<BirthDate>, IValueObject<DateOnly>
{
    public const int MaxAgeYears = 150;

    /// <summary>Value.</summary>
    public DateOnly Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private BirthDate(DateOnly value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static BirthDate Of(DateOnly value)
    {
        if (value == default)
        {
            throw new IdentityException("Birth date cannot be empty.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (value > today)
        {
            throw new IdentityException("Birth date cannot be in the future.");
        }

        if (value < today.AddYears(-MaxAgeYears))
        {
            throw new IdentityException(
                $"Birth date cannot be more than {MaxAgeYears} years ago.");
        }

        return new(value);
    }

    /// <summary>
    ///     Calculates the age in full years as of the specified date.
    /// </summary>
    public int GetAge(DateOnly asOfDate)
    {
        if (asOfDate < Value)
        {
            throw new IdentityException(
                "The reference date cannot be earlier than the birth date.");
        }

        var age = asOfDate.Year - Value.Year;

        if (asOfDate < Value.AddYears(age))
        {
            age--;
        }

        return age;
    }

    /// <inheritdoc />
    public int CompareTo(BirthDate other) => Value.CompareTo(other.Value);

    public static bool operator <(BirthDate left, BirthDate right) => left.Value < right.Value;

    public static bool operator >(BirthDate left, BirthDate right) => left.Value > right.Value;

    public static bool operator <=(BirthDate left, BirthDate right) => left.Value <= right.Value;

    public static bool operator >=(BirthDate left, BirthDate right) => left.Value >= right.Value;

    /// <inheritdoc />
    public override string ToString() => Value.ToString("O");
}