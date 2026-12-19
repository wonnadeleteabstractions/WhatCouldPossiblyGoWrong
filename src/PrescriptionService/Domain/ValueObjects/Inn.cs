using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the International Nonproprietary Name (INN) of an active substance, e.g. 'Paracetamol'.
/// </summary>
public readonly record struct Inn : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 200;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Inn(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Inn Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PrescriptionException("International nonproprietary name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new PrescriptionException(
                $"International nonproprietary name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new PrescriptionException("International nonproprietary name cannot contain line breaks.");
        }

        return new Inn(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}