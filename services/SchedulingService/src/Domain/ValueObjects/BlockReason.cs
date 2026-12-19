using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the reason a schedule slot was blocked, e.g. 'Lunch break' or 'Meeting'.
/// </summary>
public readonly record struct BlockReason : IValueObject<string>
{
    public const int MinLength = 1;
    public const int MaxLength = 200;

    /// <summary>Value.</summary>
    public string Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private BlockReason(string value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static BlockReason Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new SchedulingException("Block reason cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length is < MinLength or > MaxLength)
        {
            throw new SchedulingException(
                $"Block reason length must be between {MinLength} and {MaxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new SchedulingException("Block reason cannot contain line breaks.");
        }

        return new BlockReason(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}