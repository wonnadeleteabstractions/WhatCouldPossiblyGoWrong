using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the name of the service that owns a file.
/// </summary>
public readonly partial record struct OwnerService : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 100;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private OwnerService(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static OwnerService Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlobException("Owner service cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new BlobException(
                $"Owner service length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!AllowedPattern().IsMatch(normalized))
        {
            throw new BlobException(
                "Owner service must start with a letter and may contain only letters, digits, dots, hyphens and underscores.");
        }

        return new OwnerService(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9._-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex AllowedPattern();
}