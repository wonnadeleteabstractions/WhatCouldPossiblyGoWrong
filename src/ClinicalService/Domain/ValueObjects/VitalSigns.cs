using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing vital signs measured during an encounter (blood pressure, pulse, temperature, etc.).
/// </summary>
public readonly record struct VitalSigns : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 2000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private VitalSigns(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static VitalSigns Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Vital signs cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Vital signs length must be between {MinLength} and {MaxLength} characters.");
        }

        return new VitalSigns(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}