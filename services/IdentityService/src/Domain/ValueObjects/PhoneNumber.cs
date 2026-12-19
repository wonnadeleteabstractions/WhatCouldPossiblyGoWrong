using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user phone number in E.164 format.
/// </summary>
public readonly record struct PhoneNumber : IValueObject<string>
{
    public const int MinLength = 8;
    public const int MaxLength = 16;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private PhoneNumber(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static PhoneNumber Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new IdentityException("Phone number cannot be empty.");
        }

        var normalized = new string(
            value.Trim().Where(c => c is not (' ' or '-' or '(' or ')')).ToArray());

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new IdentityException(
                $"Phone number length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!normalized.StartsWith('+') ||
            normalized[1] is < '1' or > '9' ||
            !normalized[1..].All(char.IsDigit))
        {
            throw new IdentityException(
                "Phone number must be in valid E.164 format (e.g., +380671234567).");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}