using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a UTC timestamp.
/// </summary>
public readonly record struct UtcTimestamp
    : IComparable<UtcTimestamp>, IValueObject<DateTimeOffset>
{
    /// <summary>Value.</summary>
    public DateTimeOffset Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private UtcTimestamp(DateTimeOffset value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static UtcTimestamp Of(DateTimeOffset value)
    {
        if (value == default)
        {
            throw new NotificationException("Timestamp cannot be empty.");
        }

        if (value.Offset != TimeSpan.Zero)
        {
            throw new NotificationException("Timestamp must be in UTC.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public int CompareTo(UtcTimestamp other) => Value.CompareTo(other.Value);

    public static bool operator <(UtcTimestamp left, UtcTimestamp right) => left.Value < right.Value;

    public static bool operator >(UtcTimestamp left, UtcTimestamp right) => left.Value > right.Value;

    public static bool operator <=(UtcTimestamp left, UtcTimestamp right) => left.Value <= right.Value;

    public static bool operator >=(UtcTimestamp left, UtcTimestamp right) => left.Value >= right.Value;

    /// <inheritdoc />
    public override string ToString() => Value.ToString("O");
}