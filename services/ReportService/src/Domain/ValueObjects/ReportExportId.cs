using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a report export ID.
/// </summary>
public readonly record struct ReportExportId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReportExportId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ReportExportId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ReportException("Report export ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}