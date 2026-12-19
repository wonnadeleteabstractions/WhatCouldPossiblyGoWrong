using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a user ID.
/// </summary>
public readonly record struct UserId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    public UserId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static UserId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new IdentityException("Notification ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}