using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

/// <summary>
///     Value Object representing why a report could not be generated.
/// </summary>
public readonly record struct ReportFailureReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 500;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReportFailureReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static ReportFailureReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ReportException("Report failure reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new ReportException(
                $"Report failure reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new ReportFailureReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}