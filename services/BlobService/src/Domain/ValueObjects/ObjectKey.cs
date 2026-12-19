using System.Text;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the key a file's content is stored under inside a bucket.
/// </summary>
public readonly record struct ObjectKey : IValueObject<string>
{
    /// <summary>Maximum key length in UTF-8 bytes (S3 limit).</summary>
    public const int MaxByteLength = 1024;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ObjectKey(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ObjectKey Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlobException("Object key cannot be empty.");
        }

        if (Encoding.UTF8.GetByteCount(value) > MaxByteLength)
        {
            throw new BlobException($"Object key cannot be longer than {MaxByteLength} bytes.");
        }

        if (value.Any(char.IsControl))
        {
            throw new BlobException("Object key cannot contain control characters.");
        }

        if (value.StartsWith('/') || value.EndsWith('/'))
        {
            throw new BlobException("Object key cannot start or end with '/'.");
        }

        foreach (var segment in value.Split('/'))
        {
            if (segment.Length == 0)
            {
                throw new BlobException("Object key cannot contain empty path segments.");
            }

            if (segment is "." or "..")
            {
                throw new BlobException("Object key cannot contain '.' or '..' path segments.");
            }
        }

        return new ObjectKey(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}