using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the reason for a visit, as described by the patient when booking.
/// </summary>
public readonly record struct VisitReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 1000;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private VisitReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static VisitReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new SchedulingException("Visit reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new SchedulingException(
                $"Visit reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new VisitReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}