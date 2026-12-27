using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;

/// <summary>
///     Defines practitioner registry operations.
/// </summary>
public interface IPractitionerService
{
    /// <summary>
    ///     Adds an active practitioner to the registry. The user and the license number must be unique.
    /// </summary>
    Task<PractitionerResponse> RegisterAsync(
        Guid userId,
        string firstName,
        string lastName,
        string profession,
        string licenseNumber,
        IReadOnlyCollection<string> specialities,
        DateTimeOffset registeredAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a practitioner.
    /// </summary>
    Task<PractitionerResponse> GetAsync(
        Guid practitionerId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves the practitioner linked to a user account.
    /// </summary>
    Task<PractitionerResponse> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a page of practitioners ordered by name.
    ///     With a facility, returns only those employed there on the specified day.
    /// </summary>
    Task<PagedResponse<PractitionerResponse>> GetPageAsync(
        Profession? profession,
        string? speciality,
        Guid? facilityId,
        bool? isActive,
        string? search,
        DateOnly date,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes the name of a practitioner.
    /// </summary>
    Task<PractitionerResponse> RenameAsync(
        Guid practitionerId,
        string firstName,
        string lastName,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Replaces the professional license. The new number must be unique.
    /// </summary>
    Task<PractitionerResponse> RenewLicenseAsync(
        Guid practitionerId,
        string licenseNumber,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Adds a medical speciality to a doctor.
    /// </summary>
    Task<PractitionerResponse> AddSpecialityAsync(
        Guid practitionerId,
        string speciality,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Removes a medical speciality.
    /// </summary>
    Task<PractitionerResponse> RemoveSpecialityAsync(
        Guid practitionerId,
        string speciality,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Deactivates a practitioner and ends all ongoing employments on the specified day.
    /// </summary>
    Task<PractitionerResponse> DeactivateAsync(
        Guid practitionerId,
        DateOnly endsOn,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Allows a deactivated practitioner to work again.
    /// </summary>
    Task<PractitionerResponse> ActivateAsync(
        Guid practitionerId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Employs a practitioner at an operating facility that accepts their profession.
    /// </summary>
    Task<PractitionerResponse> EmployAsync(
        Guid practitionerId,
        Guid employmentId,
        Guid facilityId,
        string jobTitle,
        DateOnly startsOn,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes the position held in an ongoing employment.
    /// </summary>
    Task<PractitionerResponse> ChangeJobTitleAsync(
        Guid practitionerId,
        Guid employmentId,
        string jobTitle,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Ends an ongoing employment on the specified day.
    /// </summary>
    Task<PractitionerResponse> EndEmploymentAsync(
        Guid practitionerId,
        Guid employmentId,
        DateOnly endsOn,
        CancellationToken cancellationToken);
}