using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Entities;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Enums;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Aggregates;

/// <summary>
///     Represents a prescription aggregate.
/// </summary>
public sealed class Prescription
{
    /// <summary>Unique identifier of the prescription.</summary>
    public PrescriptionId Id { get; }

    /// <summary>Identifier of the patient the medication is prescribed to.</summary>
    public PatientId PatientId { get; }

    /// <summary>Identifier of the doctor who issued the prescription.</summary>
    public PrescriberId PrescriberId { get; }

    /// <summary>Identifier of the facility where the prescription was issued.</summary>
    public FacilityId FacilityId { get; }

    /// <summary>Identifier of the encounter in which the prescription was issued.</summary>
    public EncounterId EncounterId { get; }

    /// <summary>Snapshot of the prescribed medication.</summary>
    public PrescribedMedication Medication { get; }

    /// <summary>Dosage regimen.</summary>
    public Dosage Dosage { get; }

    /// <summary>Number of packages prescribed.</summary>
    public Quantity PrescribedQuantity { get; }

    /// <summary>Justification for prescribing despite a known allergy of the patient.</summary>
    public AllergyOverrideReason? AllergyOverrideReason { get; }

    /// <summary>Current lifecycle status of the prescription.</summary>
    public PrescriptionStatus Status { get; private set; }

    /// <summary>Date and time when the prescription was issued (UTC).</summary>
    public UtcTimestamp IssuedAt { get; }

    /// <summary>Date and time until which the prescription can be dispensed (UTC).</summary>
    public UtcTimestamp ValidUntil { get; }

    /// <summary>Date and time when the prescription was revoked (UTC).</summary>
    public UtcTimestamp? RevokedAt { get; private set; }

    /// <summary>Reason the prescription was revoked.</summary>
    public RevocationReason? RevocationReason { get; private set; }

    private readonly List<Dispense> _dispenses = [];

    /// <summary>Dispenses made against the prescription.</summary>
    public IReadOnlyCollection<Dispense> Dispenses => _dispenses.AsReadOnly();

    /// <summary>Number of packages dispensed so far.</summary>
    public int DispensedQuantity => _dispenses.Sum(d => d.Quantity.Value);

    /// <summary>Number of packages that can still be dispensed.</summary>
    public int RemainingQuantity => PrescribedQuantity.Value - DispensedQuantity;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Prescription()
    {
        Medication = null!;
        Dosage = null!;
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Prescription(
        PrescriptionId id,
        PatientId patientId,
        PrescriberId prescriberId,
        FacilityId facilityId,
        EncounterId encounterId,
        PrescribedMedication medication,
        Dosage dosage,
        Quantity prescribedQuantity,
        AllergyOverrideReason? allergyOverrideReason,
        UtcTimestamp issuedAt,
        UtcTimestamp validUntil)
    {
        if (validUntil <= issuedAt)
        {
            throw new PrescriptionException("A prescription must remain valid after the time it was issued.");
        }

        Id = id;
        PatientId = patientId;
        PrescriberId = prescriberId;
        FacilityId = facilityId;
        EncounterId = encounterId;
        Medication = medication;
        Dosage = dosage;
        PrescribedQuantity = prescribedQuantity;
        AllergyOverrideReason = allergyOverrideReason;
        IssuedAt = issuedAt;
        ValidUntil = validUntil;
        Status = PrescriptionStatus.Active;
    }

    /// <summary>
    ///     Issues a new prescription.
    /// </summary>
    public static Prescription Issue(
        Guid id,
        Guid patientId,
        Guid prescriberId,
        Guid facilityId,
        Guid encounterId,
        PrescribedMedication medication,
        Dosage dosage,
        int prescribedQuantity,
        DateTimeOffset issuedAt,
        DateTimeOffset validUntil,
        string? allergyOverrideReason = null)
    {
        ArgumentNullException.ThrowIfNull(medication);
        ArgumentNullException.ThrowIfNull(dosage);

        return new Prescription(
            PrescriptionId.Of(id),
            PatientId.Of(patientId),
            PrescriberId.Of(prescriberId),
            FacilityId.Of(facilityId),
            EncounterId.Of(encounterId),
            medication,
            dosage,
            Quantity.Of(prescribedQuantity),
            allergyOverrideReason is not null ? ValueObjects.AllergyOverrideReason.Of(allergyOverrideReason) : null,
            UtcTimestamp.Of(issuedAt),
            UtcTimestamp.Of(validUntil));
    }

    /// <summary>
    ///     Dispenses all or part of the remaining quantity.
    /// </summary>
    public Dispense Dispense(
        Guid dispenseId,
        Guid pharmacyId,
        Guid pharmacistId,
        Guid productId,
        string productTradeName,
        int quantity,
        DateTimeOffset dispensedAt)
    {
        if (Status is PrescriptionStatus.Revoked)
        {
            throw new PrescriptionException("This prescription has been revoked and can no longer be dispensed.");
        }

        if (Status is PrescriptionStatus.Dispensed)
        {
            throw new PrescriptionException("This prescription has already been fully dispensed.");
        }

        var timestamp = UtcTimestamp.Of(dispensedAt);

        if (timestamp < IssuedAt)
        {
            throw new PrescriptionException(
                "The dispensing time cannot be earlier than the time the prescription was issued.");
        }

        if (IsExpired(timestamp))
        {
            throw new PrescriptionException("This prescription has expired and can no longer be dispensed.");
        }

        var dispensedQuantity = Quantity.Of(quantity);

        if (dispensedQuantity.Value > RemainingQuantity)
        {
            throw new PrescriptionException(
                $"Only {RemainingQuantity} package(s) can still be dispensed under this prescription.");
        }

        var dispense = Entities.Dispense.Create(
            DispenseId.Of(dispenseId),
            PharmacyId.Of(pharmacyId),
            PharmacistId.Of(pharmacistId),
            ProductId.Of(productId),
            TradeName.Of(productTradeName),
            dispensedQuantity,
            timestamp);

        _dispenses.Add(dispense);

        Status = RemainingQuantity == 0
            ? PrescriptionStatus.Dispensed
            : PrescriptionStatus.PartiallyDispensed;

        return dispense;
    }

    /// <summary>
    ///     Revokes the prescription so that the remaining quantity can no longer be dispensed.
    /// </summary>
    public void Revoke(string reason, DateTimeOffset revokedAt)
    {
        if (Status is PrescriptionStatus.Revoked)
        {
            return;
        }

        if (Status is PrescriptionStatus.Dispensed)
        {
            throw new PrescriptionException("This prescription has already been fully dispensed and cannot be revoked.");
        }

        var timestamp = UtcTimestamp.Of(revokedAt);

        if (timestamp < IssuedAt)
        {
            throw new PrescriptionException(
                "The revocation time cannot be earlier than the time the prescription was issued.");
        }

        RevocationReason = ValueObjects.RevocationReason.Of(reason);
        RevokedAt = timestamp;
        Status = PrescriptionStatus.Revoked;
    }

    /// <summary>
    ///     Checks whether the prescription has expired at the specified UTC time.
    /// </summary>
    public bool IsExpired(DateTimeOffset now) => IsExpired(UtcTimestamp.Of(now));

    /// <summary>
    ///     Checks whether anything can still be dispensed at the specified UTC time.
    /// </summary>
    public bool CanBeDispensed(DateTimeOffset now) =>
        Status is PrescriptionStatus.Active or PrescriptionStatus.PartiallyDispensed
        && !IsExpired(now);

    private bool IsExpired(UtcTimestamp now) => now > ValidUntil;
}