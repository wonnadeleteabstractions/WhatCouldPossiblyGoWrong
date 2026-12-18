using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the justification for granting access to a medical card.
/// </summary>
public readonly record struct AccessGrantReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 1000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private AccessGrantReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static AccessGrantReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Access grant reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Access grant reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new AccessGrantReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}