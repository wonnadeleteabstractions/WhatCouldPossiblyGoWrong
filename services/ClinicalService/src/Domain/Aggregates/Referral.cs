using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;

/// <summary>
///     Represents a referral aggregate.
/// </summary>
public sealed class Referral
{
    /// <summary>Unique identifier of the referral.</summary>
    public ReferralId Id { get; }

    /// <summary>Identifier of the referred patient.</summary>
    public PatientId PatientId { get; }

    /// <summary>Identifier of the doctor who issued the referral.</summary>
    public DoctorId IssuedByDoctorId { get; }

    /// <summary>Medical speciality the patient is referred to.</summary>
    public Speciality Speciality { get; }

    /// <summary>Reason for the referral.</summary>
    public ReferralReason Reason { get; }

    /// <summary>Date and time when the referral was issued (UTC).</summary>
    public UtcTimestamp IssuedAt { get; }

    /// <summary>Date and time until which the referral can be used (UTC).</summary>
    public UtcTimestamp ValidUntil { get; }

    /// <summary>Current lifecycle status of the referral.</summary>
    public ReferralStatus Status { get; private set; }

    /// <summary>Identifier of the encounter in which the referral was used.</summary>
    public EncounterId? UsedInEncounterId { get; private set; }

    /// <summary>Date and time when the referral was used (UTC).</summary>
    public UtcTimestamp? UsedAt { get; private set; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Referral()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Referral(
        ReferralId id,
        PatientId patientId,
        DoctorId issuedByDoctorId,
        Speciality speciality,
        ReferralReason reason,
        UtcTimestamp issuedAt,
        UtcTimestamp validUntil)
    {
        if (validUntil <= issuedAt)
        {
            throw new ClinicalException("A referral must remain valid after the time it was issued.");
        }

        Id = id;
        PatientId = patientId;
        IssuedByDoctorId = issuedByDoctorId;
        Speciality = speciality;
        Reason = reason;
        IssuedAt = issuedAt;
        ValidUntil = validUntil;
        Status = ReferralStatus.Active;
    }

    /// <summary>
    ///     Issues a new referral.
    /// </summary>
    public static Referral Issue(
        Guid id,
        Guid patientId,
        Guid issuedByDoctorId,
        string speciality,
        string reason,
        DateTimeOffset issuedAt,
        DateTimeOffset validUntil)
    {
        return new Referral(
            ReferralId.Of(id),
            ValueObjects.PatientId.Of(patientId),
            DoctorId.Of(issuedByDoctorId),
            ValueObjects.Speciality.Of(speciality),
            ReferralReason.Of(reason),
            UtcTimestamp.Of(issuedAt),
            UtcTimestamp.Of(validUntil));
    }

    /// <summary>
    ///     Redeems the referral in an encounter.
    /// </summary>
    public void Use(Guid encounterId, DateTimeOffset usedAt)
    {
        var encounter = EncounterId.Of(encounterId);

        if (Status is ReferralStatus.Used && UsedInEncounterId == encounter)
        {
            return;
        }

        if (Status is not ReferralStatus.Active)
        {
            throw new ClinicalException(
                $"This referral is {Status.ToString().ToLowerInvariant()} and can no longer be used.");
        }

        var timestamp = UtcTimestamp.Of(usedAt);

        if (timestamp < IssuedAt)
        {
            throw new ClinicalException(
                "The usage time cannot be earlier than the time the referral was issued.");
        }

        if (IsExpired(timestamp))
        {
            throw new ClinicalException("This referral has expired and can no longer be used.");
        }

        UsedInEncounterId = encounter;
        UsedAt = timestamp;
        Status = ReferralStatus.Used;
    }

    /// <summary>
    ///     Cancels an unused referral.
    /// </summary>
    public void Cancel()
    {
        if (Status is ReferralStatus.Cancelled)
        {
            return;
        }

        if (Status is ReferralStatus.Used)
        {
            throw new ClinicalException("This referral has already been used and cannot be cancelled.");
        }

        Status = ReferralStatus.Cancelled;
    }

    /// <summary>
    ///     Checks whether the referral has expired at the specified UTC time.
    /// </summary>
    public bool IsExpired(DateTimeOffset now) => IsExpired(UtcTimestamp.Of(now));

    /// <summary>
    ///     Checks whether the referral can be used at the specified UTC time.
    /// </summary>
    public bool CanBeUsed(DateTimeOffset now) =>
        Status is ReferralStatus.Active && !IsExpired(now);

    private bool IsExpired(UtcTimestamp now) => now > ValidUntil;
}