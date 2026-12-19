using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the position a practitioner holds at a facility, e.g. 'Head of the therapy department'.
/// </summary>
public readonly record struct JobTitle : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 150;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private JobTitle(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static JobTitle Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new RegistryException("Job title cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new RegistryException(
                $"Job title length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new RegistryException("Job title cannot contain line breaks.");
        }

        return new JobTitle(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}