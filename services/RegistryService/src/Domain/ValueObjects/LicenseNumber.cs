using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the number of a license issued to a facility or a practitioner.
/// </summary>
public readonly record struct LicenseNumber : IValueObject<string>
{
    public const int MinLength = 3;
    public const int MaxLength = 50;

    /// <summary>Value, normalized to upper case.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private LicenseNumber(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static LicenseNumber Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new RegistryException("License number cannot be empty.");
        }

        var normalized = value.Trim().ToUpperInvariant();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new RegistryException(
                $"License number length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!normalized.All(c => char.IsLetterOrDigit(c) || c is '-' or '/' or ' '))
        {
            throw new RegistryException(
                "License number can contain only letters, digits, spaces, '-' and '/'.");
        }

        return new LicenseNumber(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}