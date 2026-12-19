using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the name of the storage bucket a file is kept in (S3 naming rules).
/// </summary>
public readonly partial record struct BucketName : IValueObject<string>
{
    public const int MinLength = 3;
    public const int MaxLength = 63;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private BucketName(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static BucketName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlobException("Bucket name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new BlobException(
                $"Bucket name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (!AllowedPattern().IsMatch(normalized))
        {
            throw new BlobException(
                "Bucket name may contain only lowercase letters, digits, dots and hyphens, and must start and end with a letter or digit.");
        }

        if (normalized.Contains("..", StringComparison.Ordinal))
        {
            throw new BlobException("Bucket name cannot contain consecutive dots.");
        }

        if (IpAddressPattern().IsMatch(normalized))
        {
            throw new BlobException("Bucket name cannot be formatted as an IP address.");
        }

        return new BucketName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[a-z0-9][a-z0-9.-]*[a-z0-9]$", RegexOptions.CultureInvariant)]
    private static partial Regex AllowedPattern();

    [GeneratedRegex(@"^\d{1,3}(\.\d{1,3}){3}$", RegexOptions.CultureInvariant)]
    private static partial Regex IpAddressPattern();
}