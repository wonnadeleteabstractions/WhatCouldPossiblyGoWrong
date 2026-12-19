using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a medical speciality of a doctor, e.g. 'Cardiology'.
/// </summary>
public readonly record struct Speciality : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 100;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Speciality(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Speciality Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new RegistryException("Speciality cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new RegistryException(
                $"Speciality length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new RegistryException("Speciality cannot contain line breaks.");
        }

        return new Speciality(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}