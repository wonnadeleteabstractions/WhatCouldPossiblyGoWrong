using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a delivery destination.
/// </summary>
public readonly record struct DeliveryDestination : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 320;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DeliveryDestination(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DeliveryDestination Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("The destination address cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"The destination address must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new NotificationException("The destination address cannot contain line breaks.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}