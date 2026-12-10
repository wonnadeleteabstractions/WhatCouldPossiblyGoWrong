using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a notification source type.
/// </summary>
public readonly partial record struct NotificationSourceType : IValueObject<string>
{
    public const int MinLength = 2;
    public const int MaxLength = 64;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationSourceType(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationSourceType Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("Notification source type cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"Notification source type length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!AllowedFormatRegex().IsMatch(normalized))
        {
            throw new NotificationException(
                "Notification source type can only contain letters, digits, '.', '-', and '_'.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[a-zA-Z0-9._-]+$", RegexOptions.Compiled)]
    private static partial Regex AllowedFormatRegex();
}