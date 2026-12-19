using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the name of a medication manufacturer.
/// </summary>
public readonly record struct ManufacturerName : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 200;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ManufacturerName(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ManufacturerName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PrescriptionException("Manufacturer name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new PrescriptionException(
                $"Manufacturer name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new PrescriptionException("Manufacturer name cannot contain line breaks.");
        }

        return new ManufacturerName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}