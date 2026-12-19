using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing an external message ID.
/// </summary>
public readonly record struct ExternalMessageId : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 256;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ExternalMessageId(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ExternalMessageId Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new NotificationException("The external message identifier cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new NotificationException(
                $"The external message identifier must be between {MinLength} and {MaxLength} characters.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}