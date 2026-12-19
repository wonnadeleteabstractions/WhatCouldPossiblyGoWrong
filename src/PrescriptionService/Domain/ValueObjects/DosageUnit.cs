using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the unit a single intake is measured in, e.g. 'tablet', 'ml' or 'drop'.
/// </summary>
public readonly record struct DosageUnit : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 50;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DosageUnit(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DosageUnit Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PrescriptionException("Dosage unit cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new PrescriptionException(
                $"Dosage unit length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new PrescriptionException("Dosage unit cannot contain line breaks.");
        }

        return new DosageUnit(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}