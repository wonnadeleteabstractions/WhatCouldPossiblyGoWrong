using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Services;

/// <summary>
///     Registry of medical facilities.
/// </summary>
public sealed class FacilityService(
    IRepository<Facility, Guid> facilityRepository,
    ILogger<FacilityService> logger) : IFacilityService
{
    /// <inheritdoc />
    public async Task<FacilityResponse> RegisterAsync(
        string name,
        string type,
        string licenseNumber,
        AddressRequest address,
        string phoneNumber,
        string? email,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);

        var license = LicenseNumber.Of(licenseNumber);
        await EnsureLicenseIsFreeAsync(license, exceptId: null, cancellationToken);

        var facility = Facility.Register(
            Guid.CreateVersion7(),
            name,
            RegistryQuery.ParseEnum<FacilityType>(type, "Facility type"),
            license.Value,
            ToAddress(address),
            phoneNumber,
            registeredAt,
            email);

        await facilityRepository.CreateAsync(facility, cancellationToken);

        logger.LogInformation(
            "Facility {FacilityId} ({FacilityType}) registered under license {LicenseNumber}",
            facility.Id, facility.Type, facility.LicenseNumber);

        return facility.ToResponse();
    }

    /// <inheritdoc />
    public async Task<FacilityResponse> GetAsync(
        Guid facilityId,
        CancellationToken cancellationToken)
    {
        var facility = await FindAsync(facilityId, tracking: false, cancellationToken);
        return facility.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PagedResponse<FacilityResponse>> GetPageAsync(
        FacilityType? type,
        FacilityStatus? status,
        string? city,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = facilityRepository
            .AsQueryable()
            .AsNoTracking();

        if (type.HasValue)
        {
            query = query.Where(f => f.Type == type.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(f => f.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var pattern = RegistryQuery.Contains(city);
            query = query.Where(f => EF.Functions.ILike(f.Address.City, pattern, RegistryQuery.LikeEscape));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = RegistryQuery.Contains(search);
            query = query.Where(f => EF.Functions.ILike(f.Name.Value, pattern, RegistryQuery.LikeEscape));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = await query
            .OrderBy(f => f.Name.Value)
            .ThenBy(f => f.Id)
            .Skip(PagedResponse<FacilityResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<FacilityResponse>(
            page.Select(f => f.ToResponse()).ToList(),
            pageNumber,
            pageSize,
            totalCount);
    }

    /// <inheritdoc />
    public Task<FacilityResponse> RenameAsync(
        Guid facilityId,
        string name,
        CancellationToken cancellationToken) =>
        ChangeAsync(facilityId, facility => facility.Rename(name), cancellationToken);

    /// <inheritdoc />
    public Task<FacilityResponse> RelocateAsync(
        Guid facilityId,
        AddressRequest address,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);

        return ChangeAsync(facilityId, facility => facility.Relocate(ToAddress(address)), cancellationToken);
    }

    /// <inheritdoc />
    public Task<FacilityResponse> ChangeContactsAsync(
        Guid facilityId,
        string phoneNumber,
        string? email,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            facilityId,
            facility => facility.ChangeContacts(phoneNumber, string.IsNullOrWhiteSpace(email) ? null : email),
            cancellationToken);

    /// <inheritdoc />
    public async Task<FacilityResponse> RenewLicenseAsync(
        Guid facilityId,
        string licenseNumber,
        CancellationToken cancellationToken)
    {
        var license = LicenseNumber.Of(licenseNumber);
        await EnsureLicenseIsFreeAsync(license, FacilityId.Of(facilityId), cancellationToken);

        return await ChangeAsync(facilityId, facility => facility.RenewLicense(license.Value), cancellationToken);
    }

    /// <inheritdoc />
    public Task<FacilityResponse> SuspendAsync(
        Guid facilityId,
        CancellationToken cancellationToken) =>
        ChangeAsync(facilityId, facility => facility.Suspend(), cancellationToken);

    /// <inheritdoc />
    public Task<FacilityResponse> ResumeAsync(
        Guid facilityId,
        CancellationToken cancellationToken) =>
        ChangeAsync(facilityId, facility => facility.Resume(), cancellationToken);

    /// <inheritdoc />
    public Task<FacilityResponse> CloseAsync(
        Guid facilityId,
        DateTimeOffset closedAt,
        CancellationToken cancellationToken) =>
        ChangeAsync(facilityId, facility => facility.Close(closedAt), cancellationToken);

    private async Task<FacilityResponse> ChangeAsync(
        Guid facilityId,
        Action<Facility> change,
        CancellationToken cancellationToken)
    {
        var facility = await FindAsync(facilityId, tracking: true, cancellationToken);

        change(facility);
        await facilityRepository.UpdateAsync(facility, cancellationToken);

        logger.LogInformation(
            "Facility {FacilityId} updated, status {FacilityStatus}",
            facility.Id, facility.Status);

        return facility.ToResponse();
    }

    private async Task<Facility> FindAsync(
        Guid facilityId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var id = FacilityId.Of(facilityId);
        var query = facilityRepository.AsQueryable();

        query = tracking ? query.AsTracking() : query.AsNoTracking();

        return await query
            .Where(f => f.Id == id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Facility {facilityId} was not found.");
    }

    private async Task EnsureLicenseIsFreeAsync(
        LicenseNumber license,
        FacilityId? exceptId,
        CancellationToken cancellationToken)
    {
        var query = facilityRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(f => f.LicenseNumber == license);

        if (exceptId is { } id)
        {
            query = query.Where(f => f.Id != id);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new ConflictException($"A facility with license {license} is already registered.");
        }
    }

    private static Address ToAddress(AddressRequest address) =>
        Address.Of(
            address.Region,
            address.City,
            address.Street,
            address.Building,
            address.PostalCode,
            address.Room);
}