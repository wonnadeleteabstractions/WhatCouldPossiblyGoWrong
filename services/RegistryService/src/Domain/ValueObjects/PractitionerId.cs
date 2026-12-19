using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a practitioner ID (doctor, nurse or pharmacist).
/// </summary>
public readonly record struct PractitionerId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private PractitionerId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static PractitionerId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new RegistryException("Practitioner ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}