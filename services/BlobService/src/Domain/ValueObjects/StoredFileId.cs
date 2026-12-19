using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a stored file ID.
/// </summary>
public readonly record struct StoredFileId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private StoredFileId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static StoredFileId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new BlobException("Stored file ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}