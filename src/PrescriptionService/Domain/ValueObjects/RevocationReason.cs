using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the reason a prescription was revoked.
/// </summary>
public readonly record struct RevocationReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 1000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private RevocationReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static RevocationReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PrescriptionException("Revocation reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new PrescriptionException(
                $"Revocation reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new RevocationReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}