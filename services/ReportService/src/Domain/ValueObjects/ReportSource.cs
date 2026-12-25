using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the source records of a report (JSON), captured when the report is requested.
/// </summary>
public readonly record struct ReportSource : IValueObject<string>
{
    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReportSource(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ReportSource Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ReportException("Report source cannot be empty.");
        }

        return new ReportSource(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}