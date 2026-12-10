using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a recipient user ID.
/// </summary>
public readonly record struct RecipientUserId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    public RecipientUserId(Guid id) => Value = id;
    
    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static RecipientUserId Of(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new NotificationException("Recipient user ID cannot be empty.");
        }

        return new(id);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}