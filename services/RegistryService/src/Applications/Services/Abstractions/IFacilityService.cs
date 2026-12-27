using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;

/// <summary>
///     Defines facility registry operations.
/// </summary>
public interface IFacilityService
{
    /// <summary>
    ///     Adds an operating facility to the registry. The license number must be unique.
    /// </summary>
    Task<FacilityResponse> RegisterAsync(
        string name,
        string type,
        string licenseNumber,
        AddressRequest address,
        string phoneNumber,
        string? email,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a facility.
    /// </summary>
    Task<FacilityResponse> GetAsync(
        Guid facilityId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a page of facilities ordered by name.
    /// </summary>
    Task<PagedResponse<FacilityResponse>> GetPageAsync(
        FacilityType? type,
        FacilityStatus? status,
        string? city,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes the official name of a facility.
    /// </summary>
    Task<FacilityResponse> RenameAsync(
        Guid facilityId,
        string name,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Moves a facility to a new address.
    /// </summary>
    Task<FacilityResponse> RelocateAsync(
        Guid facilityId,
        AddressRequest address,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes the contact details of a facility.
    /// </summary>
    Task<FacilityResponse> ChangeContactsAsync(
        Guid facilityId,
        string phoneNumber,
        string? email,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Replaces the license a facility operates under. The new number must be unique.
    /// </summary>
    Task<FacilityResponse> RenewLicenseAsync(
        Guid facilityId,
        string licenseNumber,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Temporarily stops a facility from operating.
    /// </summary>
    Task<FacilityResponse> SuspendAsync(
        Guid facilityId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Resumes operation of a suspended facility.
    /// </summary>
    Task<FacilityResponse> ResumeAsync(
        Guid facilityId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Permanently closes a facility.
    /// </summary>
    Task<FacilityResponse> CloseAsync(
        Guid facilityId,
        DateTimeOffset closedAt,
        CancellationToken cancellationToken);
}