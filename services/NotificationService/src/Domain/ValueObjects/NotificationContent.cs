using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the content of a notification.
/// </summary>
public readonly record struct NotificationContent : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 4000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationContent(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationContent Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("Notification content cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"Notification content length must be between {MinLength} and {MaxLength} characters.");
        }

        return new NotificationContent(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}