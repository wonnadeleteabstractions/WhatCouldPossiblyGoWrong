using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a relative client route for a notification.
/// </summary>
public readonly record struct NotificationLink : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 2048;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationLink(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationLink Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("Notification link cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"Notification link length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!normalized.StartsWith('/') || normalized.StartsWith("//", StringComparison.Ordinal))
        {
            throw new NotificationException(
                "Notification link must be a relative route starting with a single '/'.");
        }

        if (normalized.Any(char.IsWhiteSpace))
        {
            throw new NotificationException("Notification link cannot contain whitespace characters.");
        }

        if (!Uri.TryCreate(normalized, UriKind.Relative, out _))
        {
            throw new NotificationException("Notification link must be a valid relative URI.");
        }

        return new NotificationLink(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}