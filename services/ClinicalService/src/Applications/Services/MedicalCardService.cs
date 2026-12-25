using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services;

/// <summary>
///     Medical cards.
/// </summary>
public sealed class MedicalCardService(
    IRepository<MedicalCard, Guid> medicalCardRepository,
    ILogger<MedicalCardService> logger) : IMedicalCardService
{
    /// <summary>
    ///     How long emergency access lasts.
    /// </summary>
    public static readonly TimeSpan EmergencyAccessDuration = TimeSpan.FromHours(24);

    /// <inheritdoc />
    public async Task<MedicalCardResponse> CreateAsync(
        Guid patientId,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken)
    {
        var existing = await FindCardAsync(patientId, tracking: false, cancellationToken);

        if (existing is not null)
        {
            return existing.ToResponse(createdAt, includeAccessGrants: true);
        }

        var medicalCard = MedicalCard.Create(Guid.CreateVersion7(), patientId, createdAt);
        await medicalCardRepository.CreateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Medical card {MedicalCardId} created for patient {PatientId}",
            medicalCard.Id, patientId);

        return medicalCard.ToResponse(createdAt, includeAccessGrants: true);
    }

    /// <inheritdoc />
    public async Task<MedicalCardResponse> GetAsync(
        Guid patientId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await RetreiveCardAsync(patientId, tracking: false, cancellationToken);
        var isPatient = patientId == requesterId;

        if (!isPatient)
        {
            EnsureAccess(medicalCard, requesterId, now);
        }

        return medicalCard.ToResponse(now, includeAccessGrants: isPatient);
    }

    /// <inheritdoc />
    public Task SetBloodTypeAsync(
        Guid patientId,
        Guid doctorId,
        BloodType bloodType,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(patientId, doctorId, now, c => c.SetBloodType(bloodType), "blood type set", cancellationToken);

    /// <inheritdoc />
    public async Task<AllergyResponse> RecordAllergyAsync(
        Guid patientId,
        Guid doctorId,
        string substance,
        string reaction,
        bool isCritical,
        DateTimeOffset recordedAt,
        CancellationToken cancellationToken)
    {
        var medicalCard = await GetAccessibleCardAsync(patientId, doctorId, recordedAt, cancellationToken);

        var allergy = medicalCard.RecordAllergy(
            Guid.CreateVersion7(),
            substance,
            reaction,
            isCritical,
            doctorId,
            recordedAt);

        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Allergy {AllergyId} recorded in medical card {MedicalCardId} by doctor {DoctorId}",
            allergy.Id, medicalCard.Id, doctorId);

        return allergy.ToResponse();
    }

    /// <inheritdoc />
    public Task UpdateAllergyReactionAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        string reaction,
        bool isCritical,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            patientId,
            doctorId,
            now,
            c => c.UpdateAllergyReaction(allergyId, reaction, isCritical),
            $"allergy {allergyId} reaction updated",
            cancellationToken);

    /// <inheritdoc />
    public Task ResolveAllergyAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(patientId, doctorId, now, c => c.ResolveAllergy(allergyId), $"allergy {allergyId} resolved", cancellationToken);

    /// <inheritdoc />
    public Task ReactivateAllergyAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(patientId, doctorId, now, c => c.ReactivateAllergy(allergyId), $"allergy {allergyId} reactivated", cancellationToken);

    /// <inheritdoc />
    public Task MarkAllergyAsEnteredInErrorAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            patientId,
            doctorId,
            now,
            c => c.MarkAllergyAsEnteredInError(allergyId),
            $"allergy {allergyId} marked as entered in error",
            cancellationToken);

    /// <inheritdoc />
    public async Task<VaccinationResponse> RecordVaccinationAsync(
        Guid patientId,
        Guid performerId,
        string vaccine,
        int dose,
        DateTimeOffset administeredAt,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await GetAccessibleCardAsync(patientId, performerId, now, cancellationToken);

        var vaccination = medicalCard.RecordVaccination(
            Guid.CreateVersion7(),
            vaccine,
            dose,
            performerId,
            administeredAt,
            now);

        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Vaccination {VaccinationId} recorded in medical card {MedicalCardId} by {PerformerId}",
            vaccination.Id, medicalCard.Id, performerId);

        return vaccination.ToResponse();
    }

    /// <inheritdoc />
    public Task MarkVaccinationAsEnteredInErrorAsync(
        Guid patientId,
        Guid practitionerId,
        Guid vaccinationId,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            patientId,
            practitionerId,
            now,
            c => c.MarkVaccinationAsEnteredInError(vaccinationId),
            $"vaccination {vaccinationId} marked as entered in error",
            cancellationToken);

    /// <inheritdoc />
    public async Task<AccessGrantResponse> GrantAccessAsync(
        Guid patientId,
        Guid doctorId,
        DateTimeOffset expiresAt,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await RetreiveCardAsync(patientId, tracking: true, cancellationToken);

        var grant = medicalCard.GrantAccess(
            Guid.CreateVersion7(),
            doctorId,
            AccessBasis.Consent,
            now,
            expiresAt);

        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Patient {PatientId} granted doctor {DoctorId} access {AccessGrantId} until {ExpiresAt}",
            patientId, doctorId, grant.Id, expiresAt);

        return grant.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<AccessGrantResponse> GrantEmergencyAccessAsync(
        Guid patientId,
        Guid doctorId,
        string reason,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await RetreiveCardAsync(patientId, tracking: true, cancellationToken);

        var grant = medicalCard.GrantAccess(
            Guid.CreateVersion7(),
            doctorId,
            AccessBasis.Emergency,
            now,
            now.Add(EmergencyAccessDuration),
            reason);

        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogWarning(
            "Doctor {DoctorId} took emergency access {AccessGrantId} to the medical card of patient {PatientId}",
            doctorId, grant.Id, patientId);

        return grant.ToResponse(now);
    }

    /// <inheritdoc />
    public async Task<AccessGrantResponse> RevokeAccessAsync(
        Guid patientId,
        Guid accessGrantId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await RetreiveCardAsync(patientId, tracking: true, cancellationToken);

        medicalCard.RevokeAccess(accessGrantId, now);
        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Patient {PatientId} revoked access {AccessGrantId}",
            patientId, accessGrantId);

        return medicalCard.AccessGrants
            .Single(g => g.Id.Value == accessGrantId)
            .ToResponse(now);
    }

    /// <summary>
    ///     Loads a card the practitioner may change, tells it to change and saves it.
    /// </summary>
    private async Task ChangeAsync(
        Guid patientId,
        Guid practitionerId,
        DateTimeOffset now,
        Action<MedicalCard> change,
        string action,
        CancellationToken cancellationToken)
    {
        var medicalCard = await GetAccessibleCardAsync(patientId, practitionerId, now, cancellationToken);

        change(medicalCard);
        await medicalCardRepository.UpdateAsync(medicalCard, cancellationToken);

        logger.LogInformation(
            "Medical card {MedicalCardId}: {Action} by {PractitionerId}",
            medicalCard.Id, action, practitionerId);
    }

    private async Task<MedicalCard> GetAccessibleCardAsync(
        Guid patientId,
        Guid practitionerId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var medicalCard = await RetreiveCardAsync(patientId, tracking: true, cancellationToken);
        EnsureAccess(medicalCard, practitionerId, now);

        return medicalCard;
    }

    private async Task<MedicalCard> RetreiveCardAsync(
        Guid patientId,
        bool tracking,
        CancellationToken cancellationToken) =>
        await FindCardAsync(patientId, tracking, cancellationToken)
            ?? throw new NotFoundException($"The patient {patientId} does not have a medical card.");

    private async Task<MedicalCard?> FindCardAsync(
        Guid patientId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var pid = PatientId.Of(patientId);
        var query = medicalCardRepository.AsQueryable();

        query = tracking ? query.AsTracking() : query.AsNoTracking();

        return await query
            .Include(m => m.Allergies)
            .Include(m => m.Vaccinations)
            .Include(m => m.AccessGrants)
            .AsSplitQuery()
            .Where(m => m.PatientId == pid)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static void EnsureAccess(MedicalCard medicalCard, Guid practitionerId, DateTimeOffset now)
    {
        if (!medicalCard.CanBeAccessedBy(practitionerId, now))
        {
            throw new ForbiddenException("You do not have access to this medical card.");
        }
    }
}