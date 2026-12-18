using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the reason a referral was issued.
/// </summary>
public readonly record struct ReferralReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 2000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReferralReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ReferralReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ClinicalException("Referral reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ClinicalException(
                $"Referral reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new ReferralReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}