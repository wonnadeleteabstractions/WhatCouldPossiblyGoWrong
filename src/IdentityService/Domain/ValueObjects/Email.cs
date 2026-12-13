using System.Net.Mail;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user email address.
/// </summary>
public readonly record struct Email : IValueObject<string>
{
    public const int MinLength = 5;
    public const int MaxLength = 254;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Email(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Email Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new IdentityException("Email cannot be empty.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new IdentityException(
                $"Email length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Any(char.IsWhiteSpace))
        {
            throw new IdentityException("Email cannot contain whitespace characters.");
        }

        var atIndex = normalized.IndexOf('@');

        if (atIndex <= 0 ||
            normalized.LastIndexOf('@') != atIndex ||
            normalized.IndexOf('.', atIndex) <= atIndex + 1 ||
            normalized.EndsWith('.') ||
            !MailAddress.TryCreate(normalized, out _))
        {
            throw new IdentityException("Email format is invalid.");
        }

        return new(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}