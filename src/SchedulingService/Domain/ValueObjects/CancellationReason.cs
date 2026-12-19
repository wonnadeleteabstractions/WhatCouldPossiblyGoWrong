using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the reason an appointment was cancelled.
/// </summary>
public readonly record struct CancellationReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 500;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private CancellationReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static CancellationReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new SchedulingException("Cancellation reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new SchedulingException(
                $"Cancellation reason length must be between {MinLength} and {MaxLength} characters.");
        }

        return new CancellationReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}