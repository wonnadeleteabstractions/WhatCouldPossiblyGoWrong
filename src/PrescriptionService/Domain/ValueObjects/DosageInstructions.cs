using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing additional intake instructions, e.g. 'after meals'.
/// </summary>
public readonly record struct DosageInstructions : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 500;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DosageInstructions(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DosageInstructions Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PrescriptionException("Dosage instructions cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new PrescriptionException(
                $"Dosage instructions length must be between {MinLength} and {MaxLength} characters.");
        }

        return new DosageInstructions(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}