using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a facility ID (clinic, hospital, laboratory or pharmacy).
/// </summary>
public readonly record struct FacilityId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private FacilityId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static FacilityId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new RegistryException("Facility ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}