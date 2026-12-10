using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a notification ID.
/// </summary>
public readonly record struct NotificationId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    public NotificationId(Guid id) => Value = id;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationId Of(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new NotificationException("Notification ID cannot be empty.");
        }

        return new(id);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}