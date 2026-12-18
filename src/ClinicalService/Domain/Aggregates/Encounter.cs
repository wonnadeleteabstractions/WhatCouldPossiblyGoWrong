using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;

/// <summary>
///     Represents an encounter aggregate.
/// </summary>
public sealed class Encounter
{
    /// <summary>Unique identifier of the encounter.</summary>
    public EncounterId Id { get; }

    /// <summary>Identifier of the examined patient.</summary>
    public PatientId PatientId { get; }

    /// <summary>Identifier of the doctor who conducts the encounter.</summary>
    public DoctorId DoctorId { get; }

    /// <summary>Identifier of the facility where the encounter takes place.</summary>
    public FacilityId FacilityId { get; }

    /// <summary>Identifier of the referral the encounter was opened with, if any.</summary>
    public ReferralId? ReferralId { get; }

    /// <summary>Short name of the clinical case.</summary>
    public CaseName? CaseName { get; private set; }

    /// <summary>Complaints reported by the patient.</summary>
    public Complaints? Complaints { get; private set; }

    /// <summary>Doctor's clinical notes.</summary>
    public ClinicalNotes? Notes { get; private set; }

    /// <summary>Measured vital signs.</summary>
    public VitalSigns? Vitals { get; private set; }

    /// <summary>Current lifecycle status of the encounter.</summary>
    public EncounterStatus Status { get; private set; }

    /// <summary>Date and time when the encounter started (UTC).</summary>
    public UtcTimestamp StartedAt { get; }

    /// <summary>Date and time when the encounter was finished (UTC).</summary>
    public UtcTimestamp? FinishedAt { get; private set; }

    private readonly List<Diagnosis> _diagnoses = [];

    /// <summary>Diagnoses established during the encounter.</summary>
    public IReadOnlyCollection<Diagnosis> Diagnoses => _diagnoses.AsReadOnly();

    /// <summary>Date and time when the record was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>The main diagnosis of the encounter, if one is set.</summary>
    public Diagnosis? PrimaryDiagnosis => _diagnoses.SingleOrDefault(d => d.IsPrimary);

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Encounter()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Encounter(
        EncounterId id,
        PatientId patientId,
        DoctorId doctorId,
        FacilityId facilityId,
        ReferralId? referralId,
        UtcTimestamp startedAt,
        UtcTimestamp createdAt)
    {
        Id = id;
        PatientId = patientId;
        DoctorId = doctorId;
        FacilityId = facilityId;
        ReferralId = referralId;
        StartedAt = startedAt;
        CreatedAt = createdAt;
        Status = EncounterStatus.InProgress;
    }

    /// <summary>
    ///     Starts a new encounter.
    /// </summary>
    public static Encounter Start(
        Guid id,
        Guid patientId,
        Guid doctorId,
        Guid facilityId,
        DateTimeOffset startedAt,
        DateTimeOffset createdAt,
        Guid? referralId = null)
    {
        return new Encounter(
            EncounterId.Of(id),
            PatientId.Of(patientId),
            DoctorId.Of(doctorId),
            FacilityId.Of(facilityId),
            referralId.HasValue ? ValueObjects.ReferralId.Of(referralId.Value) : null,
            UtcTimestamp.Of(startedAt),
            UtcTimestamp.Of(createdAt));
    }

    /// <summary>
    ///     Names the clinical case.
    /// </summary>
    public void NameCase(string? caseName)
    {
        EnsureInProgress();
        CaseName = caseName is not null ? ValueObjects.CaseName.Of(caseName) : null;
    }

    /// <summary>
    ///     Records the patient's complaints.
    /// </summary>
    public void RecordComplaints(string? complaints)
    {
        EnsureInProgress();
        Complaints = complaints is not null ? ValueObjects.Complaints.Of(complaints) : null;
    }

    /// <summary>
    ///     Records the doctor's clinical notes.
    /// </summary>
    public void RecordNotes(string? notes)
    {
        EnsureInProgress();
        Notes = notes is not null ? ClinicalNotes.Of(notes) : null;
    }

    /// <summary>
    ///     Records measured vital signs.
    /// </summary>
    public void RecordVitals(string? vitals)
    {
        EnsureInProgress();
        Vitals = vitals is not null ? VitalSigns.Of(vitals) : null;
    }

    /// <summary>
    ///     Establishes a diagnosis. The first diagnosis automatically becomes primary.
    /// </summary>
    public Diagnosis AddDiagnosis(
        Guid diagnosisId,
        string icd10Code,
        string name,
        DiagnosisCertainty certainty,
        DateTimeOffset createdAt,
        bool isPrimary = false)
    {
        EnsureInProgress();

        var code = Icd10Code.Of(icd10Code);
        var timestamp = UtcTimestamp.Of(createdAt);

        if (timestamp < StartedAt)
        {
            throw new ClinicalException(
                "The diagnosis time cannot be earlier than the time the encounter started.");
        }

        if (_diagnoses.Any(d => !d.IsRefuted && d.Icd10Code == code))
        {
            throw new ClinicalException($"Diagnosis '{code}' has already been established in this encounter.");
        }

        var diagnosis = Diagnosis.Create(
            DiagnosisId.Of(diagnosisId),
            code,
            DiagnosisName.Of(name),
            certainty,
            timestamp);

        _diagnoses.Add(diagnosis);

        if (isPrimary || PrimaryDiagnosis is null)
        {
            SetPrimary(diagnosis);
        }

        return diagnosis;
    }

    /// <summary>
    ///     Makes the specified diagnosis the main diagnosis of the encounter.
    /// </summary>
    public void MarkDiagnosisAsPrimary(Guid diagnosisId)
    {
        EnsureInProgress();
        SetPrimary(GetDiagnosis(diagnosisId));
    }

    /// <summary>
    ///     Confirms a provisional diagnosis.
    /// </summary>
    public void ConfirmDiagnosis(Guid diagnosisId)
    {
        EnsureInProgress();
        GetDiagnosis(diagnosisId).Confirm();
    }

    /// <summary>
    ///     Rules a diagnosis out. If it was primary, the encounter is left without a primary diagnosis
    ///     until another one is marked as primary.
    /// </summary>
    public void RefuteDiagnosis(Guid diagnosisId)
    {
        EnsureInProgress();
        GetDiagnosis(diagnosisId).Refute();
    }

    /// <summary>
    ///     Finishes the encounter and locks it for editing. Requires a primary diagnosis.
    /// </summary>
    public void Finish(DateTimeOffset finishedAt)
    {
        if (Status is EncounterStatus.Finished)
        {
            return;
        }

        EnsureInProgress();

        var timestamp = UtcTimestamp.Of(finishedAt);

        if (timestamp < StartedAt)
        {
            throw new ClinicalException(
                "The finish time cannot be earlier than the time the encounter started.");
        }

        if (PrimaryDiagnosis is null)
        {
            throw new ClinicalException("An encounter cannot be finished without a primary diagnosis.");
        }

        FinishedAt = timestamp;
        Status = EncounterStatus.Finished;
    }

    /// <summary>
    ///     Marks the encounter as created by mistake.
    /// </summary>
    public void MarkAsEnteredInError() => Status = EncounterStatus.EnteredInError;

    private void SetPrimary(Diagnosis diagnosis)
    {
        if (diagnosis.IsPrimary)
        {
            return;
        }

        diagnosis.MarkAsPrimary();

        foreach (var other in _diagnoses.Where(d => d.IsPrimary && d.Id != diagnosis.Id))
        {
            other.UnmarkAsPrimary();
        }
    }

    private Diagnosis GetDiagnosis(Guid diagnosisId)
    {
        var id = DiagnosisId.Of(diagnosisId);

        return _diagnoses.SingleOrDefault(d => d.Id == id)
            ?? throw new ClinicalException("The diagnosis was not found in this encounter.");
    }

    private void EnsureInProgress()
    {
        if (Status is EncounterStatus.Finished)
        {
            throw new ClinicalException("This encounter has been finished and can no longer be changed.");
        }

        if (Status is EncounterStatus.EnteredInError)
        {
            throw new ClinicalException("This encounter was entered in error and can no longer be changed.");
        }
    }
}