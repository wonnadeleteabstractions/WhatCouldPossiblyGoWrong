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
///     Referrals to specialists.
/// </summary>
public sealed class ReferralService(
    IRepository<Referral, Guid> referralRepository,
    IRepository<MedicalCard, Guid> medicalCardRepository,
    ILogger<ReferralService> logger) : IReferralService
{
    /// <inheritdoc />
    public async Task<ReferralResponse> IssueAsync(
        Guid patientId,
        Guid doctorId,
        string speciality,
        string reason,
        DateTimeOffset validUntil,
        DateTimeOffset issuedAt,
        CancellationToken cancellationToken)
    {
        await EnsureMedicalCardAccessAsync(PatientId.Of(patientId), doctorId, issuedAt, cancellationToken);

        var referral = Referral.Issue(
            Guid.CreateVersion7(),
            patientId,
            doctorId,
            speciality,
            reason,
            issuedAt,
            validUntil);

        await referralRepository.CreateAsync(referral, cancellationToken);

        logger.LogInformation(
            "Referral {ReferralId} to {Speciality} issued by doctor {DoctorId} for patient {PatientId}",
            referral.Id, referral.Speciality, doctorId, patientId);

        return referral.ToResponse(issuedAt);
    }

    /// <inheritdoc />
    public async Task<ReferralResponse> GetAsync(
        Guid referralId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var referral = await FindReferralAsync(referralId, tracking: false, cancellationToken);

        var isParticipant = referral.PatientId.Value == requesterId || referral.IssuedByDoctorId.Value == requesterId;

        if (!isParticipant && !await HasMedicalCardAccessAsync(referral.PatientId, requesterId, now, cancellationToken))
        {
            throw ReferralNotFound(referralId);
        }

        return referral.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<PagedResponse<ReferralResponse>> GetPatientReferralsAsync(
        Guid patientId,
        Guid requesterId,
        ReferralStatus? status,
        int pageNumber,
        int pageSize,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var pid = PatientId.Of(patientId);

        if (patientId != requesterId)
        {
            await EnsureMedicalCardAccessAsync(pid, requesterId, now, cancellationToken);
        }

        var query = referralRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(r => r.PatientId == pid);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = await query
            .OrderByDescending(r => r.IssuedAt.Value)
            .Skip(PagedResponse<ReferralResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<ReferralResponse>(
            page.Select(r => r.ToResponse(now)).ToList(),
            pageNumber,
            pageSize,
            totalCount);
    }

    /// <inheritdoc />
    public async Task<ReferralResponse> CancelAsync(
        Guid referralId,
        Guid doctorId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var referral = await FindReferralAsync(referralId, tracking: true, cancellationToken);

        if (referral.IssuedByDoctorId.Value != doctorId)
        {
            throw ReferralNotFound(referralId);
        }

        referral.Cancel();
        await referralRepository.UpdateAsync(referral, cancellationToken);

        logger.LogInformation(
            "Referral {ReferralId} cancelled by doctor {DoctorId}",
            referralId, doctorId);

        return referral.ToResponse(now);
    }

    private async Task<Referral> FindReferralAsync(
        Guid referralId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var rid = ReferralId.Of(referralId);
        var query = referralRepository.AsQueryable();

        query = tracking ? query.AsTracking() : query.AsNoTracking();

        return await query
            .Where(r => r.Id == rid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw ReferralNotFound(referralId);
    }

    private async Task EnsureMedicalCardAccessAsync(
        PatientId patientId,
        Guid doctorId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        if (!await HasMedicalCardAccessAsync(patientId, doctorId, now, cancellationToken))
        {
            throw new ForbiddenException("You do not have access to this patient's medical records.");
        }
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

    private static NotFoundException ReferralNotFound(Guid referralId) =>
        new($"Referral {referralId} was not found.");
}