using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a substance that causes an allergic reaction.
/// </summary>
public readonly record struct AllergySubstance : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 200;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private AllergySubstance(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static AllergySubstance Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Allergy substance cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Allergy substance length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new ClinicalException("Allergy substance cannot contain line breaks.");
        }

        return new AllergySubstance(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}