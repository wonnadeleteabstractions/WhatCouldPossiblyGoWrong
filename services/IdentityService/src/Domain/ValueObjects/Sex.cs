using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user's biological sex.
/// </summary>
public readonly record struct Sex : IValueObject<string>
{
    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Sex(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static Sex Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new IdentityException("Sex cannot be empty.");
        }

        return value.Trim().ToLowerInvariant() switch
        {
            "male" or "m" => Male,
            "female" or "f" => Female,
            "other" => Other,
            _ => throw new IdentityException(
                "Sex must be one of the following values: Male, Female, Other.")
        };
    }

    public static readonly Sex Male = new("Male");
    public static readonly Sex Female = new("Female");
    public static readonly Sex Other = new("Other");

    /// <inheritdoc />
    public override string ToString() => Value;
}