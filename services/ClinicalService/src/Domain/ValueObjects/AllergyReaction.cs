using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a description of an allergic reaction.
/// </summary>
public readonly record struct AllergyReaction : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 1000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private AllergyReaction(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static AllergyReaction Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Allergy reaction cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Allergy reaction length must be between {MinLength} and {MaxLength} characters.");
        }

        return new AllergyReaction(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}