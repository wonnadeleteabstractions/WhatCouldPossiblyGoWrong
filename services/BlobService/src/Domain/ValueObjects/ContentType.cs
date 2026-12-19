using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the MIME type of a file's content.
/// </summary>
public readonly partial record struct ContentType : IValueObject<string>
{
    public const int MaxLength = 255;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ContentType(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object. The value is normalized to lowercase.
    /// </summary>
    public static ContentType Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlobException("Content type cannot be empty.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
        {
            throw new BlobException($"Content type cannot be longer than {MaxLength} characters.");
        }

        if (!MimeTypePattern().IsMatch(normalized))
        {
            throw new BlobException("Content type must be a MIME type in the form 'type/subtype', without parameters.");
        }

        return new ContentType(normalized);
    }

    /// <summary>Top-level type, e.g. <c>image</c> for <c>image/png</c>.</summary>
    public string Type => Value[..Value.IndexOf('/', StringComparison.Ordinal)];

    /// <summary>Subtype, e.g. <c>png</c> for <c>image/png</c>.</summary>
    public string Subtype => Value[(Value.IndexOf('/', StringComparison.Ordinal) + 1)..];

    /// <inheritdoc />
    public override string ToString() => Value;

    // RFC 6838 restricted-name: up to 127 chars each, starting with a letter or digit
    [GeneratedRegex(@"^[a-z0-9][a-z0-9!#$&^_.+-]{0,126}/[a-z0-9][a-z0-9!#$&^_.+-]{0,126}$", RegexOptions.CultureInvariant)]
    private static partial Regex MimeTypePattern();
}