using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services;

/// <summary>
///     Encounters (patient visits).
/// </summary>
public sealed class EncounterService(
    IRepository<Encounter, Guid> encounterRepository,
    IRepository<Referral, Guid> referralRepository,
    IRepository<MedicalCard, Guid> medicalCardRepository,
    ILogger<EncounterService> logger) : IEncounterService
{
    /// <inheritdoc />
    public async Task<EncounterResponse> CreateAsync(
        Guid patientId,
        Guid doctorId,
        Guid facilityId,
        Guid referralId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken)
    {
        var rid = ReferralId.Of(referralId);
        var pid = PatientId.Of(patientId);

        var exists = await encounterRepository.ExistsAsync(e => e.ReferralId == rid, cancellationToken);

        if (exists)
        {
            throw new ConflictException("Encounter with this referral already taken.");
        }

        var referral = await referralRepository
            .AsQueryable()
            .AsTracking()
            .Where(r => r.Id == rid && r.PatientId == pid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Referral {referralId} was not found for this patient.");

        var encounter = Encounter.Start(
            Guid.CreateVersion7(),
            patientId,
            doctorId,
            facilityId,
            referralId,
            startedAt);

        referral.Use(encounter.Id.Value, startedAt);

        await encounterRepository.CreateAsync(encounter, cancellationToken);
        await referralRepository.UpdateAsync(referral, cancellationToken);

        logger.LogInformation(
            "Encounter {EncounterId} started by doctor {DoctorId} for patient {PatientId} with referral {ReferralId}",
            encounter.Id, doctorId, patientId, referralId);

        return encounter.ToResponse();
    }

    /// <inheritdoc />
    public async Task<EncounterResponse> GetAsync(
        Guid encounterId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var eid = EncounterId.Of(encounterId);

        var encounter = await encounterRepository
            .AsQueryable()
            .AsNoTracking()
            .Include(e => e.Diagnoses)
            .Where(e => e.Id == eid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw EncounterNotFound(encounterId);

        var isParticipant = encounter.PatientId.Value == requesterId || encounter.DoctorId.Value == requesterId;

        if (!isParticipant && !await HasMedicalCardAccessAsync(encounter.PatientId, requesterId, now, cancellationToken))
        {
            throw EncounterNotFound(encounterId);
        }

        return encounter.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PagedResponse<EncounterResponse>> GetPatientEncountersAsync(
        Guid patientId,
        Guid requesterId,
        int pageNumber,
        int pageSize,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var pid = PatientId.Of(patientId);

        if (patientId != requesterId && !await HasMedicalCardAccessAsync(pid, requesterId, now, cancellationToken))
        {
            throw new ForbiddenException("You do not have access to this patient's medical records.");
        }

        var query = encounterRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.PatientId == pid);

        return await GetPageAsync(query, pageNumber, pageSize, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResponse<EncounterResponse>> GetDoctorEncountersAsync(
        Guid doctorId,
        EncounterStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var did = DoctorId.Of(doctorId);

        var query = encounterRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.DoctorId == did);

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        return await GetPageAsync(query, pageNumber, pageSize, cancellationToken);
    }

    /// <inheritdoc />
    public Task<EncounterResponse> NameCaseAsync(
        Guid encounterId,
        Guid doctorId,
        string? caseName,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.NameCase(caseName), "case named", cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> RecordComplaintsAsync(
        Guid encounterId,
        Guid doctorId,
        string? complaints,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.RecordComplaints(complaints), "complaints recorded", cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> RecordNotesAsync(
        Guid encounterId,
        Guid doctorId,
        string? notes,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.RecordNotes(notes), "notes recorded", cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> RecordVitalsAsync(
        Guid encounterId,
        Guid doctorId,
        string? vitals,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.RecordVitals(vitals), "vitals recorded", cancellationToken);

    /// <inheritdoc />
    public async Task<DiagnosisResponse> AddDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        string icd10Code,
        string name,
        DiagnosisCertainty certainty,
        bool isPrimary,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken)
    {
        var encounter = await FindConductedEncounterAsync(encounterId, doctorId, cancellationToken);

        var diagnosis = encounter.AddDiagnosis(
            Guid.CreateVersion7(),
            icd10Code,
            name,
            certainty,
            createdAt,
            isPrimary);

        await encounterRepository.UpdateAsync(encounter, cancellationToken);

        logger.LogInformation(
            "Diagnosis {DiagnosisId} ({Icd10Code}) added to encounter {EncounterId} by doctor {DoctorId}",
            diagnosis.Id, diagnosis.Icd10Code, encounterId, doctorId);

        return diagnosis.ToResponse();
    }

    /// <inheritdoc />
    public Task<EncounterResponse> MarkDiagnosisAsPrimaryAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            encounterId,
            doctorId,
            e => e.MarkDiagnosisAsPrimary(diagnosisId),
            $"diagnosis {diagnosisId} marked as primary",
            cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> ConfirmDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            encounterId,
            doctorId,
            e => e.ConfirmDiagnosis(diagnosisId),
            $"diagnosis {diagnosisId} confirmed",
            cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> RefuteDiagnosisAsync(
        Guid encounterId,
        Guid doctorId,
        Guid diagnosisId,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            encounterId,
            doctorId,
            e => e.RefuteDiagnosis(diagnosisId),
            $"diagnosis {diagnosisId} refuted",
            cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> FinishAsync(
        Guid encounterId,
        Guid doctorId,
        DateTimeOffset finishedAt,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.Finish(finishedAt), "finished", cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> MarkAsEnteredInErrorAsync(
        Guid encounterId,
        Guid doctorId,
        CancellationToken cancellationToken) =>
        ChangeAsync(encounterId, doctorId, e => e.MarkAsEnteredInError(), "marked as entered in error", cancellationToken);

    /// <summary>
    ///     Loads an encounter of the doctor, tells it to change, saves and returns it.
    /// </summary>
    private async Task<EncounterResponse> ChangeAsync(
        Guid encounterId,
        Guid doctorId,
        Action<Encounter> change,
        string action,
        CancellationToken cancellationToken)
    {
        var encounter = await FindConductedEncounterAsync(encounterId, doctorId, cancellationToken);

        change(encounter);
        await encounterRepository.UpdateAsync(encounter, cancellationToken);

        logger.LogInformation(
            "Encounter {EncounterId}: {Action} by doctor {DoctorId}",
            encounterId, action, doctorId);

        return encounter.ToResponse();
    }

    /// <summary>
    ///     Loads a tracked encounter conducted by the doctor; anyone else gets "not found".
    /// </summary>
    private async Task<Encounter> FindConductedEncounterAsync(
        Guid encounterId,
        Guid doctorId,
        CancellationToken cancellationToken)
    {
        var eid = EncounterId.Of(encounterId);
        var did = DoctorId.Of(doctorId);

        return await encounterRepository
            .AsQueryable()
            .AsTracking()
            .Include(e => e.Diagnoses)
            .Where(e => e.Id == eid && e.DoctorId == did)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw EncounterNotFound(encounterId);
    }

    private async Task<bool> HasMedicalCardAccessAsync(
        PatientId patientId,
        Guid doctorId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await medicalCardRepository
            .AsQueryable()
            .AsNoTracking()
            .Include(m => m.AccessGrants)
            .Where(m => m.PatientId == patientId)
            .SingleOrDefaultAsync(cancellationToken);

        return medicalCard?.CanBeAccessedBy(doctorId, now) ?? false;
    }

    private static async Task<PagedResponse<EncounterResponse>> GetPageAsync(
        IQueryable<Encounter> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var page = await query
            .Include(e => e.Diagnoses)
            .OrderByDescending(e => e.StartedAt.Value)
            .Skip(PagedResponse<EncounterResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<EncounterResponse>(
            page.Select(e => e.ToResponse()).ToList(),
            pageNumber,
            pageSize,
            totalCount);
    }

    private static NotFoundException EncounterNotFound(Guid encounterId) =>
        new($"Encounter {encounterId} was not found.");
}