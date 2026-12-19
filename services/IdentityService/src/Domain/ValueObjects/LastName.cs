using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user's last name.
/// </summary>
public readonly record struct LastName : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 100;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private LastName(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static LastName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new IdentityException("Last name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new IdentityException(
                $"Last name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!char.IsLetter(normalized[0]) ||
            !char.IsLetter(normalized[^1]) ||
            !normalized.All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '’'))
        {
            throw new IdentityException("Last name contains invalid characters.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}