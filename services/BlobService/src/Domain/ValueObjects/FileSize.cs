using System.Globalization;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the size of a file's content in bytes.
/// </summary>
public readonly record struct FileSize : IValueObject<long>
{
    /// <summary>Smallest allowed size: empty files are not accepted.</summary>
    public const long MinValue = 1;

    /// <summary>Largest allowed size: 5 GiB, the S3 single-upload limit.</summary>
    public const long MaxValue = 5L * 1024 * 1024 * 1024;

    /// <summary>Value in bytes.</summary>
    public long Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private FileSize(long value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static FileSize Of(long value)
    {
        if (value is < MinValue or > MaxValue)
        {
            throw new BlobException(
                $"File size must be between {MinValue} and {MaxValue} bytes.");
        }

        return new FileSize(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}