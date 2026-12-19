using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing free-form clinical notes written by a doctor.
/// </summary>
public readonly record struct ClinicalNotes : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 8000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ClinicalNotes(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ClinicalNotes Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Clinical notes cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Clinical notes length must be between {MinLength} and {MaxLength} characters.");
        }

        return new ClinicalNotes(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}