using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;

/// <summary>
///     Represents an allergy recorded in a patient's medical card.
/// </summary>
public sealed class Allergy
{
    /// <summary>Unique identifier of the allergy record.</summary>
    public AllergyId Id { get; }

    /// <summary>Substance that causes the allergic reaction.</summary>
    public AllergySubstance Substance { get; }

    /// <summary>Indicates whether the allergy is life-threatening.</summary>
    public bool IsCritical { get; private set; }

    /// <summary>Description of the allergic reaction.</summary>
    public AllergyReaction Reaction { get; private set; }

    /// <summary>Current clinical status of the allergy.</summary>
    public AllergyStatus Status { get; private set; }

    /// <summary>Identifier of the doctor who recorded the allergy.</summary>
    public DoctorId RecordedByDoctorId { get; }

    /// <summary>Date and time when the allergy was recorded (UTC).</summary>
    public UtcTimestamp RecordedAt { get; }

    /// <summary>Indicates whether the allergy is currently present.</summary>
    public bool IsActive => Status is AllergyStatus.Active;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Allergy()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Allergy(
        AllergyId id,
        AllergySubstance substance,
        AllergyReaction reaction,
        bool isCritical,
        DoctorId recordedByDoctorId,
        UtcTimestamp recordedAt)
    {
        Id = id;
        Substance = substance;
        Reaction = reaction;
        IsCritical = isCritical;
        RecordedByDoctorId = recordedByDoctorId;
        RecordedAt = recordedAt;
        Status = AllergyStatus.Active;
    }

    /// <summary>
    ///     Creates a new active allergy record.
    /// </summary>
    internal static Allergy Create(
        AllergyId id,
        AllergySubstance substance,
        AllergyReaction reaction,
        bool isCritical,
        DoctorId recordedByDoctorId,
        UtcTimestamp recordedAt) =>
        new(id, substance, reaction, isCritical, recordedByDoctorId, recordedAt);

    /// <summary>
    ///     Updates the description of the reaction and its criticality.
    /// </summary>
    internal void UpdateReaction(AllergyReaction reaction, bool isCritical)
    {
        EnsureNotEnteredInError();

        Reaction = reaction;
        IsCritical = isCritical;
    }

    /// <summary>
    ///     Marks the allergy as no longer manifesting.
    /// </summary>
    internal void Resolve()
    {
        EnsureNotEnteredInError();
        Status = AllergyStatus.Resolved;
    }

    /// <summary>
    ///     Marks a previously resolved allergy as present again.
    /// </summary>
    internal void Reactivate()
    {
        EnsureNotEnteredInError();
        Status = AllergyStatus.Active;
    }

    /// <summary>
    ///     Marks the record as created by mistake.
    /// </summary>
    internal void MarkAsEnteredInError() => Status = AllergyStatus.EnteredInError;

    private void EnsureNotEnteredInError()
    {
        if (Status is AllergyStatus.EnteredInError)
        {
            throw new ClinicalException(
                "This allergy record was entered in error and can no longer be changed.");
        }
    }
}