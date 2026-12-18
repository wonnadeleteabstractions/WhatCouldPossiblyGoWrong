using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;

/// <summary>
///     Represents a patient's medical card aggregate.
/// </summary>
public sealed class MedicalCard
{
    /// <summary>Unique identifier of the medical card.</summary>
    public MedicalCardId Id { get; }

    /// <summary>Identifier of the patient who owns the card.</summary>
    public PatientId PatientId { get; }

    /// <summary>Patient's blood type.</summary>
    public BloodType? BloodType { get; private set; }

    private readonly List<Allergy> _allergies = [];

    /// <summary>Allergies recorded in the card.</summary>
    public IReadOnlyCollection<Allergy> Allergies => _allergies.AsReadOnly();

    private readonly List<Vaccination> _vaccinations = [];

    /// <summary>Vaccinations recorded in the card.</summary>
    public IReadOnlyCollection<Vaccination> Vaccinations => _vaccinations.AsReadOnly();

    private readonly List<AccessGrant> _accessGrants = [];

    /// <summary>Access grants issued for the card.</summary>
    public IReadOnlyCollection<AccessGrant> AccessGrants => _accessGrants.AsReadOnly();

    /// <summary>Date and time when the card was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Indicates whether the patient has at least one active life-threatening allergy.</summary>
    public bool HasCriticalAllergies => _allergies.Any(a => a.IsActive && a.IsCritical);

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private MedicalCard()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private MedicalCard(
        MedicalCardId id,
        PatientId patientId,
        BloodType? bloodType,
        UtcTimestamp createdAt)
    {
        Id = id;
        PatientId = patientId;
        BloodType = bloodType;
        CreatedAt = createdAt;
    }

    /// <summary>
    ///     Opens a new medical card for a patient.
    /// </summary>
    public static MedicalCard Create(
        Guid id,
        Guid patientId,
        DateTimeOffset createdAt,
        BloodType? bloodType = null)
    {
        EnsureBloodTypeIsValid(bloodType);

        return new MedicalCard(
            MedicalCardId.Of(id),
            PatientId.Of(patientId),
            bloodType,
            UtcTimestamp.Of(createdAt));
    }

    /// <summary>
    ///     Records the patient's blood type.
    /// </summary>
    public void SetBloodType(BloodType bloodType)
    {
        EnsureBloodTypeIsValid(bloodType);
        BloodType = bloodType;
    }

    /// <summary>
    ///     Records a new active allergy.
    /// </summary>
    public Allergy RecordAllergy(
        Guid allergyId,
        string substance,
        string reaction,
        bool isCritical,
        Guid recordedByDoctorId,
        DateTimeOffset recordedAt)
    {
        var allergySubstance = AllergySubstance.Of(substance);
        var timestamp = EnsureNotBeforeCreation(recordedAt, "allergy record");

        if (_allergies.Any(a => a.IsActive
                && string.Equals(a.Substance.Value, allergySubstance.Value, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ClinicalException(
                $"An active allergy to '{allergySubstance}' is already recorded in this medical card.");
        }

        var allergy = Allergy.Create(
            AllergyId.Of(allergyId),
            allergySubstance,
            AllergyReaction.Of(reaction),
            isCritical,
            DoctorId.Of(recordedByDoctorId),
            timestamp);

        _allergies.Add(allergy);
        return allergy;
    }

    /// <summary>
    ///     Updates the reaction description and criticality of an allergy.
    /// </summary>
    public void UpdateAllergyReaction(Guid allergyId, string reaction, bool isCritical) =>
        GetAllergy(allergyId).UpdateReaction(AllergyReaction.Of(reaction), isCritical);

    /// <summary>
    ///     Marks an allergy as no longer manifesting.
    /// </summary>
    public void ResolveAllergy(Guid allergyId) => GetAllergy(allergyId).Resolve();

    /// <summary>
    ///     Marks a previously resolved allergy as present again.
    /// </summary>
    public void ReactivateAllergy(Guid allergyId)
    {
        var allergy = GetAllergy(allergyId);

        if (_allergies.Any(a => a.IsActive
                && a.Id != allergy.Id
                && string.Equals(a.Substance.Value, allergy.Substance.Value, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ClinicalException(
                $"An active allergy to '{allergy.Substance}' is already recorded in this medical card.");
        }

        allergy.Reactivate();
    }

    /// <summary>
    ///     Marks an allergy record as created by mistake.
    /// </summary>
    public void MarkAllergyAsEnteredInError(Guid allergyId) =>
        GetAllergy(allergyId).MarkAsEnteredInError();

    /// <summary>
    ///     Records an administered vaccine dose.
    /// </summary>
    public Vaccination RecordVaccination(
        Guid vaccinationId,
        string vaccine,
        int dose,
        Guid performerId,
        DateTimeOffset administeredAt,
        DateTimeOffset createdAt)
    {
        var vaccineName = VaccineName.Of(vaccine);
        var vaccineDose = VaccineDose.Of(dose);
        var administered = UtcTimestamp.Of(administeredAt);
        var created = EnsureNotBeforeCreation(createdAt, "vaccination record");

        if (administered > created)
        {
            throw new ClinicalException("A vaccination cannot be recorded before it was administered.");
        }

        if (_vaccinations.Any(v => v.IsSameDoseAs(vaccineName, vaccineDose)))
        {
            throw new ClinicalException(
                $"Dose {vaccineDose} of '{vaccineName}' is already recorded in this medical card.");
        }

        var vaccination = Vaccination.Create(
            VaccinationId.Of(vaccinationId),
            vaccineName,
            vaccineDose,
            PerformerId.Of(performerId),
            administered,
            created);

        _vaccinations.Add(vaccination);

        return vaccination;
    }

    /// <summary>
    ///     Marks a vaccination record as created by mistake.
    /// </summary>
    public void MarkVaccinationAsEnteredInError(Guid vaccinationId)
    {
        var id = VaccinationId.Of(vaccinationId);
        var vaccination = _vaccinations.SingleOrDefault(v => v.Id == id)
            ?? throw new ClinicalException("The vaccination was not found in this medical card.");

        vaccination.MarkAsEnteredInError();
    }

    /// <summary>
    ///     Grants a doctor time-limited access to the card.
    /// </summary>
    public AccessGrant GrantAccess(
        Guid accessGrantId,
        Guid doctorId,
        AccessBasis basis,
        DateTimeOffset grantedAt,
        DateTimeOffset expiresAt,
        string? reason = null)
    {
        var doctor = DoctorId.Of(doctorId);
        var granted = EnsureNotBeforeCreation(grantedAt, "access grant");

        if (_accessGrants.Any(g => g.DoctorId == doctor && g.IsActive(granted)))
        {
            throw new ClinicalException(
                "This doctor already has active access to the medical card.");
        }

        var grant = AccessGrant.Create(
            AccessGrantId.Of(accessGrantId),
            doctor,
            basis,
            reason is not null ? AccessGrantReason.Of(reason) : null,
            granted,
            UtcTimestamp.Of(expiresAt),
            granted);

        _accessGrants.Add(grant);

        return grant;
    }

    /// <summary>
    ///     Revokes an access grant before it expires.
    /// </summary>
    public void RevokeAccess(Guid accessGrantId, DateTimeOffset revokedAt)
    {
        var id = AccessGrantId.Of(accessGrantId);
        var grant = _accessGrants.SingleOrDefault(g => g.Id == id)
            ?? throw new ClinicalException("The access grant was not found in this medical card.");

        grant.Revoke(UtcTimestamp.Of(revokedAt));
    }

    /// <summary>
    ///     Checks whether a doctor may read the card at the specified UTC time.
    /// </summary>
    public bool CanBeAccessedBy(Guid doctorId, DateTimeOffset now)
    {
        var doctor = DoctorId.Of(doctorId);
        var timestamp = UtcTimestamp.Of(now);

        return _accessGrants.Any(g => g.DoctorId == doctor && g.IsActive(timestamp));
    }

    /// <summary>
    ///     Throws if the doctor may not read the card at the specified UTC time.
    /// </summary>
    public void EnsureCanBeAccessedBy(Guid doctorId, DateTimeOffset now)
    {
        if (!CanBeAccessedBy(doctorId, now))
        {
            throw new ClinicalException("The doctor does not have access to this medical card.");
        }
    }

    private Allergy GetAllergy(Guid allergyId)
    {
        var id = AllergyId.Of(allergyId);

        return _allergies.SingleOrDefault(a => a.Id == id)
            ?? throw new ClinicalException("The allergy was not found in this medical card.");
    }

    private UtcTimestamp EnsureNotBeforeCreation(DateTimeOffset value, string subject)
    {
        var timestamp = UtcTimestamp.Of(value);

        if (timestamp < CreatedAt)
        {
            throw new ClinicalException(
                $"The {subject} time cannot be earlier than the time the medical card was created.");
        }

        return timestamp;
    }

    private static void EnsureBloodTypeIsValid(BloodType? bloodType)
    {
        if (bloodType.HasValue && !Enum.IsDefined(bloodType.Value))
        {
            throw new ClinicalException("The specified blood type is invalid.");
        }
    }
}