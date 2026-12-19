using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a person's last name.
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
            throw new RegistryException("Last name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new RegistryException(
                $"Last name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!char.IsLetter(normalized[0]) ||
            !char.IsLetter(normalized[^1]) ||
            !normalized.All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '’'))
        {
            throw new RegistryException("Last name contains invalid characters.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}