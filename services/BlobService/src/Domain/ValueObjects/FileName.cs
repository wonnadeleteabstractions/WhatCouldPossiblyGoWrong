using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the original name of an uploaded file.
/// </summary>
public readonly record struct FileName : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 255;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private FileName(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static FileName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlobException("File name cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new BlobException(
                $"File name length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('/') || normalized.Contains('\\'))
        {
            throw new BlobException("File name cannot contain path separators.");
        }

        if (normalized.Any(char.IsControl))
        {
            throw new BlobException("File name cannot contain control characters.");
        }

        if (normalized is "." or "..")
        {
            throw new BlobException("File name cannot be '.' or '..'.");
        }

        return new FileName(normalized);
    }

    /// <summary>
    ///     File extension including the leading dot, in lowercase, or an empty string when there is none.
    /// </summary>
    public string Extension => Path.GetExtension(Value).ToLowerInvariant();

    /// <inheritdoc />
    public override string ToString() => Value;
}