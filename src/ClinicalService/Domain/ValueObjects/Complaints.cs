using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the complaints reported by a patient during an encounter.
/// </summary>
public readonly record struct Complaints : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 4000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Complaints(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Complaints Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Complaints cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Complaints length must be between {MinLength} and {MaxLength} characters.");
        }

        return new Complaints(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}