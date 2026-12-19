using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a pharmacy ID.
/// </summary>
public readonly record struct PharmacyId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private PharmacyId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static PharmacyId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new PrescriptionException("Pharmacy ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}