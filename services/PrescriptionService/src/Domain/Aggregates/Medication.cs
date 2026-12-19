using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Enums;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Aggregates;

/// <summary>
///     Represents a medication catalog entry aggregate that doctors prescribe from.
/// </summary>
public sealed class Medication
{
    /// <summary>Unique identifier of the medication.</summary>
    public MedicationId Id { get; }

    /// <summary>International Nonproprietary Name of the active substance.</summary>
    public Inn Inn { get; }

    /// <summary>Name of the manufacturer.</summary>
    public ManufacturerName Manufacturer { get; private set; }

    /// <summary>Pharmaceutical dosage form.</summary>
    public MedicationForm Form { get; }

    /// <summary>Amount of active substance per dosage unit.</summary>
    public MedicationStrength Strength { get; }

    /// <summary>Indicates whether the medication can be dispensed only by prescription.</summary>
    public bool IsPrescriptionRequired { get; private set; }

    /// <summary>Indicates whether the medication can currently be prescribed.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Date and time when the catalog entry was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Medication()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Medication(
        MedicationId id,
        Inn inn,
        ManufacturerName manufacturer,
        MedicationForm form,
        MedicationStrength strength,
        bool isPrescriptionRequired,
        UtcTimestamp createdAt)
    {
        if (!Enum.IsDefined(form))
        {
            throw new PrescriptionException("The specified medication form is invalid.");
        }

        Id = id;
        Inn = inn;
        Manufacturer = manufacturer;
        Form = form;
        Strength = strength;
        IsPrescriptionRequired = isPrescriptionRequired;
        CreatedAt = createdAt;
        IsActive = true;
    }

    /// <summary>
    ///     Adds a new active medication to the catalog.
    /// </summary>
    public static Medication Create(
        Guid id,
        string inn,
        string manufacturer,
        MedicationForm form,
        string strength,
        bool isPrescriptionRequired,
        DateTimeOffset createdAt)
    {
        return new Medication(
            MedicationId.Of(id),
            Inn.Of(inn),
            ManufacturerName.Of(manufacturer),
            form,
            MedicationStrength.Of(strength),
            isPrescriptionRequired,
            UtcTimestamp.Of(createdAt));
    }

    /// <summary>
    ///     Changes the manufacturer name, e.g. after a rebranding or a correction.
    /// </summary>
    public void ChangeManufacturer(string manufacturer) =>
        Manufacturer = ManufacturerName.Of(manufacturer);

    /// <summary>
    ///     Sets whether the medication can be dispensed only by prescription.
    /// </summary>
    public void ChangePrescriptionRequirement(bool isPrescriptionRequired) =>
        IsPrescriptionRequired = isPrescriptionRequired;

    /// <summary>
    ///     Makes the medication available for prescribing again.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    ///     Withdraws the medication from prescribing. Existing prescriptions are not affected.
    /// </summary>
    public void Deactivate() => IsActive = false;

    /// <summary>
    ///     Takes a snapshot of the medication to be stored in a new prescription.
    /// </summary>
    public PrescribedMedication ToPrescribedMedication()
    {
        if (!IsActive)
        {
            throw new PrescriptionException(
                "This medication has been withdrawn from the catalog and can no longer be prescribed.");
        }

        return PrescribedMedication.Of(Id.Value, Inn.Value, Form, Strength.Value);
    }
}