using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a delivery error message.
/// </summary>
public readonly record struct DeliveryErrorMessage : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 1000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private DeliveryErrorMessage(string value) => Value = value;
    
    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static DeliveryErrorMessage Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("The error description cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length > MaxLength)
        {
            normalized = normalized[..MaxLength];
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}