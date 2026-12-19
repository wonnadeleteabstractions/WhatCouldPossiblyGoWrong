using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a human-readable diagnosis name.
/// </summary>
public readonly record struct DiagnosisName : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 300;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DiagnosisName(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DiagnosisName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Diagnosis name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Diagnosis name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new ClinicalException("Diagnosis name cannot contain line breaks.");
        }

        return new DiagnosisName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}