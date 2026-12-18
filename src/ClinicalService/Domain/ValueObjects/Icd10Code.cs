using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing an ICD-10 diagnosis code.
/// </summary>
public readonly partial record struct Icd10Code : IValueObject<string>
{
    public const int MinLength = 3;
    public const int MaxLength = 8;

    /// <summary>Value, normalized to upper case.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Icd10Code(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Icd10Code Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("ICD-10 code cannot be empty.");
        }

        var normalized = value.Trim().ToUpperInvariant();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"ICD-10 code length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!Icd10Pattern().IsMatch(normalized))
        {
            throw new ClinicalException(
                "ICD-10 code must be a letter followed by two digits and an optional subcategory, e.g. 'J06.9'.");
        }

        return new Icd10Code(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex(@"^[A-Z][0-9]{2}(\.[0-9A-Z]{1,4})?$", RegexOptions.CultureInvariant)]
    private static partial Regex Icd10Pattern();
}