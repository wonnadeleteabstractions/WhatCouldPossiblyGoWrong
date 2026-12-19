using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;

/// <summary>
///     Defines encounter management operations.
/// </summary>
public interface IEncounterService
{
    /// <summary>
    ///     Starts an encounter with the specified referral and redeems the referral.
    /// </summary>
    Task<EncounterResponse> CreateAsync(
        Guid patientId,
        Guid doctorId,
        Guid facilityId,
        Guid referralId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves an encounter visible to the requester.
    /// </summary>
    Task<EncounterResponse> GetAsync(
        Guid encounterId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a paginated list of the patient's encounters, newest first.
    /// </summary>
    Task<PagedResponse<EncounterResponse>> GetPatientEncountersAsync(
        Guid patientId,
        Guid requesterId,
        int pageNumber,
        int pageSize,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a paginated list of encounters conducted by the doctor.
    /// </summary>
    Task<PagedResponse<EncounterResponse>> GetDoctorEncountersAsync(
        Guid doctorId,
        EncounterStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Names the clinical case of the encounter.
    /// </summary>
    Task<EncounterResponse> NameCaseAsync(
        Guid encounterId,
        Guid doctorId,
        string? caseName,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records the patient's complaints.
    /// </summary>
    Task<EncounterResponse> RecordComplaintsAsync(
        Guid encounterId,
        Guid doctorId,
        string? complaints,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records the doctor's clinical notes.
    /// </summary>
    Task<EncounterResponse> RecordNotesAsync(
        Guid encounterId,
        Guid doctorId,
        string? notes,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records measured vital signs.
    /// </summary>
    Task<EncounterResponse> RecordVitalsAsync(
        Guid encounterId,
        Guid doctorId,
        string? vitals,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Establishes a diagnosis. The first diagnosis of the encounter automatically becomes primary.
    /// </summary>
    Task<DiagnosisResponse> AddDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        string icd10Code,
        string name,
        DiagnosisCertainty certainty,
        bool isPrimary,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Makes the specified diagnosis the main diagnosis of the encounter.
    /// </summary>
    Task<EncounterResponse> MarkDiagnosisAsPrimaryAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Confirms a provisional diagnosis.
    /// </summary>
    Task<EncounterResponse> ConfirmDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Rules a diagnosis out.
    /// </summary>
    Task<EncounterResponse> RefuteDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Finishes the encounter and locks it for editing. Requires a primary diagnosis.
    /// </summary>
    Task<EncounterResponse> FinishAsync(
        Guid encounterId,
        Guid doctorId,
        DateTimeOffset finishedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks the encounter as created by mistake.
    /// </summary>
    Task<EncounterResponse> MarkAsEnteredInErrorAsync(
        Guid encounterId,
        Guid doctorId,
        CancellationToken cancellationToken);
}