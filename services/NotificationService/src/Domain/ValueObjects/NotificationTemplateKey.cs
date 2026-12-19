using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

public readonly partial record struct NotificationTemplateKey : IValueObject<string>
{
    public const int MinLength = 2;
    public const int MaxLength = 100;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationTemplateKey(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationTemplateKey Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("Notification template key cannot be empty.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"Notification template key length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!AllowedFormatRegex().IsMatch(normalized))
        {
            throw new NotificationException(
                "Notification template key must contain only lowercase letters, digits, and single '.', '-', or '_' separators.");
        }

        return new NotificationTemplateKey(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[a-z0-9]+([._-][a-z0-9]+)*$", RegexOptions.Compiled)]
    private static partial Regex AllowedFormatRegex();
}