using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the ID of a file kept in the blob service.
/// </summary>
public readonly record struct FileId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private FileId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static FileId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ReportException("File ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}