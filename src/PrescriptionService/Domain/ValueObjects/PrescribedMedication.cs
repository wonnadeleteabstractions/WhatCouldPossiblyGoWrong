using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Enums;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a snapshot of the medication as it was prescribed.
/// </summary>
public sealed record PrescribedMedication : IValueObject
{
    /// <summary>Identifier of the medication in the catalog.</summary>
    public MedicationId MedicationId { get; }

    /// <summary>International Nonproprietary Name of the active substance, e.g. 'Amoxicillin'.</summary>
    public Inn Inn { get; }

    /// <summary>Pharmaceutical dosage form, e.g. tablet or capsule.</summary>
    public MedicationForm Form { get; }

    /// <summary>Amount of active substance per dosage unit, e.g. '500 mg'.</summary>
    public MedicationStrength Strength { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private PrescribedMedication(
        MedicationId medicationId,
        Inn inn,
        MedicationForm form,
        MedicationStrength strength)
    {
        MedicationId = medicationId;
        Inn = inn;
        Form = form;
        Strength = strength;
    }

    /// <summary>
    ///     Wraps the provided values into a Value Object.
    /// </summary>
    public static PrescribedMedication Of(
        Guid medicationId,
        string inn,
        MedicationForm form,
        string strength)
    {
        if (!Enum.IsDefined(form))
        {
            throw new PrescriptionException("The specified medication form is invalid.");
        }

        return new PrescribedMedication(
            MedicationId.Of(medicationId),
            Inn.Of(inn),
            form,
            MedicationStrength.Of(strength));
    }

    /// <inheritdoc />
    public override string ToString() => $"{Inn} {Strength} ({Form})";
}