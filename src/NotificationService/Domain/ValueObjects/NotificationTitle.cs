using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a notification title.
/// </summary>
public readonly record struct NotificationTitle : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 200;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationTitle(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationTitle Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("Notification title cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"Notification title length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new NotificationException("Notification title cannot contain line breaks.");
        }

        return new NotificationTitle(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}