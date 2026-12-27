using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Services;

/// <summary>
///     Registry of medical workers and their employment at facilities.
/// </summary>
public sealed class PractitionerService(
    IRepository<Practitioner, Guid> practitionerRepository,
    IRepository<Facility, Guid> facilityRepository,
    ILogger<PractitionerService> logger) : IPractitionerService
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> RegisterAsync(
        Guid userId,
        string firstName,
        string lastName,
        string profession,
        string licenseNumber,
        IReadOnlyCollection<string> specialities,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(specialities);

        var uid = UserId.Of(userId);
        var license = LicenseNumber.Of(licenseNumber);

        if (await practitionerRepository.AsQueryable().AsNoTracking().AnyAsync(p => p.UserId == uid, cancellationToken))
        {
            throw new ConflictException($"User {userId} is already registered as a practitioner.");
        }

        await EnsureLicenseIsFreeAsync(license, exceptId: null, cancellationToken);

        var practitioner = Practitioner.Register(
            Guid.CreateVersion7(),
            userId,
            firstName,
            lastName,
            RegistryQuery.ParseEnum<Profession>(profession, "Profession"),
            license.Value,
            registeredAt);

        foreach (var speciality in specialities)
        {
            practitioner.AddSpeciality(speciality);
        }

        await practitionerRepository.CreateAsync(practitioner, cancellationToken);

        logger.LogInformation(
            "Practitioner {PractitionerId} ({Profession}) registered for user {UserId}",
            practitioner.Id, practitioner.Profession, userId);

        return practitioner.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PractitionerResponse> GetAsync(
        Guid practitionerId,
        CancellationToken cancellationToken)
    {
        var practitioner = await FindAsync(practitionerId, tracking: false, cancellationToken);
        return practitioner.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PractitionerResponse> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var uid = UserId.Of(userId);

        var practitioner = await practitionerRepository
            .AsQueryable()
            .AsNoTracking()
            .Include(p => p.Employments)
            .Where(p => p.UserId == uid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("You are not registered as a practitioner.");

        return practitioner.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PagedResponse<PractitionerResponse>> GetPageAsync(
        Profession? profession,
        string? speciality,
        Guid? facilityId,
        bool? isActive,
        string? search,
        DateOnly date,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = practitionerRepository
            .AsQueryable()
            .AsNoTracking();

        if (facilityId.HasValue)
        {
            var fid = FacilityId.Of(facilityId.Value);

            if (!await facilityRepository.AsQueryable().AsNoTracking().AnyAsync(f => f.Id == fid, cancellationToken))
            {
                throw new NotFoundException($"Facility {facilityId} was not found.");
            }

            query = query.Where(p => p.IsActive && p.Employments.Any(e =>
                e.FacilityId == fid
                && e.Period.StartsOn <= date
                && (e.Period.EndsOn == null || e.Period.EndsOn >= date)));
        }

        if (profession.HasValue)
        {
            query = query.Where(p => p.Profession == profession.Value);
        }

        if (!string.IsNullOrWhiteSpace(speciality))
        {
            var value = Speciality.Of(speciality);
            query = query.Where(p => p.Specialities.Contains(value));
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = RegistryQuery.Contains(search);
            query = query.Where(p =>
                EF.Functions.ILike(p.LastName.Value, pattern, RegistryQuery.LikeEscape)
                || EF.Functions.ILike(p.FirstName.Value, pattern, RegistryQuery.LikeEscape));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = await query
            .Include(p => p.Employments)
            .OrderBy(p => p.LastName.Value)
            .ThenBy(p => p.FirstName.Value)
            .ThenBy(p => p.Id)
            .Skip(PagedResponse<PractitionerResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResponse<PractitionerResponse>(
            page.Select(p => p.ToResponse()).ToList(),
            pageNumber,
            pageSize,
            totalCount);
    }

    /// <inheritdoc />
    public Task<PractitionerResponse> RenameAsync(
        Guid practitionerId,
        string firstName,
        string lastName,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.Rename(firstName, lastName), cancellationToken);

    /// <inheritdoc />
    public async Task<PractitionerResponse> RenewLicenseAsync(
        Guid practitionerId,
        string licenseNumber,
        CancellationToken cancellationToken)
    {
        var license = LicenseNumber.Of(licenseNumber);
        await EnsureLicenseIsFreeAsync(license, PractitionerId.Of(practitionerId), cancellationToken);

        return await ChangeAsync(
            practitionerId,
            practitioner => practitioner.RenewLicense(license.Value),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<PractitionerResponse> AddSpecialityAsync(
        Guid practitionerId,
        string speciality,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.AddSpeciality(speciality), cancellationToken);

    /// <inheritdoc />
    public Task<PractitionerResponse> RemoveSpecialityAsync(
        Guid practitionerId,
        string speciality,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.RemoveSpeciality(speciality), cancellationToken);

    /// <inheritdoc />
    public Task<PractitionerResponse> DeactivateAsync(
        Guid practitionerId,
        DateOnly endsOn,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.Deactivate(endsOn), cancellationToken);

    /// <inheritdoc />
    public Task<PractitionerResponse> ActivateAsync(
        Guid practitionerId,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.Activate(), cancellationToken);

    /// <inheritdoc />
    public async Task<PractitionerResponse> EmployAsync(
        Guid practitionerId,
        Guid employmentId,
        Guid facilityId,
        string jobTitle,
        DateOnly startsOn,
        CancellationToken cancellationToken)
    {
        var fid = FacilityId.Of(facilityId);

        var facility = await facilityRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(f => f.Id == fid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Facility {facilityId} was not found.");

        return await ChangeAsync(
            practitionerId,
            practitioner => practitioner.Employ(employmentId, facility, jobTitle, startsOn),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<PractitionerResponse> ChangeJobTitleAsync(
        Guid practitionerId,
        Guid employmentId,
        string jobTitle,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.ChangeJobTitle(employmentId, jobTitle), cancellationToken);

    /// <inheritdoc />
    public Task<PractitionerResponse> EndEmploymentAsync(
        Guid practitionerId,
        Guid employmentId,
        DateOnly endsOn,
        CancellationToken cancellationToken) =>
        ChangeAsync(practitionerId, practitioner => practitioner.EndEmployment(employmentId, endsOn), cancellationToken);

    private async Task<PractitionerResponse> ChangeAsync(
        Guid practitionerId,
        Action<Practitioner> change,
        CancellationToken cancellationToken)
    {
        var practitioner = await FindAsync(practitionerId, tracking: true, cancellationToken);

        change(practitioner);
        await practitionerRepository.UpdateAsync(practitioner, cancellationToken);

        logger.LogInformation(
            "Practitioner {PractitionerId} updated, active {IsActive}",
            practitioner.Id, practitioner.IsActive);

        return practitioner.ToResponse();
    }

    private async Task<Practitioner> FindAsync(
        Guid practitionerId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var id = PractitionerId.Of(practitionerId);
        var query = practitionerRepository.AsQueryable();

        query = tracking ? query.AsTracking() : query.AsNoTracking();

        return await query
            .Include(p => p.Employments)
            .Where(p => p.Id == id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Practitioner {practitionerId} was not found.");
    }

    private async Task EnsureLicenseIsFreeAsync(
        LicenseNumber license,
        PractitionerId? exceptId,
        CancellationToken cancellationToken)
    {
        var query = practitionerRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(p => p.LicenseNumber == license);

        if (exceptId is { } id)
        {
            query = query.Where(p => p.Id != id);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new ConflictException($"A practitioner with license {license} is already registered.");
        }
    }
}