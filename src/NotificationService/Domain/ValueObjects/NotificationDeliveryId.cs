using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a notification delivery ID.
/// </summary>
public readonly record struct NotificationDeliveryId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationDeliveryId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static NotificationDeliveryId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new NotificationException("The delivery identifier cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}