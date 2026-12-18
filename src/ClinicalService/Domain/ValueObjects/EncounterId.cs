using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

/// <summary>
///     Value Object representing an encounter ID.
/// </summary>
public readonly record struct EncounterId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private EncounterId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static EncounterId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ClinicalException("Encounter ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}