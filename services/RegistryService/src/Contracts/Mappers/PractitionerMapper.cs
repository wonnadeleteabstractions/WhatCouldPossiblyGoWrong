using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Entities;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Mappers;

/// <summary>
///     Maps practitioners to their response representation.
/// </summary>
public static class PractitionerMapper
{
    /// <summary>
    ///     Maps a practitioner to its response representation; employments are listed newest first.
    /// </summary>
    public static PractitionerResponse ToResponse(this Practitioner practitioner) =>
        new(
            practitioner.Id.Value,
            practitioner.UserId.Value,
            practitioner.FirstName.Value,
            practitioner.LastName.Value,
            practitioner.FullName,
            practitioner.Profession.ToString(),
            practitioner.LicenseNumber.Value,
            practitioner.Specialities
                .Select(s => s.Value)
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToList(),
            practitioner.IsActive,
            practitioner.RegisteredAt.Value,
            practitioner.Employments
                .OrderByDescending(e => e.Period.StartsOn)
                .Select(e => e.ToResponse())
                .ToList());

    /// <summary>
    ///     Maps an employment to its response representation.
    /// </summary>
    public static EmploymentResponse ToResponse(this Employment employment) =>
        new(
            employment.Id.Value,
            employment.FacilityId.Value,
            employment.JobTitle.Value,
            employment.Period.StartsOn,
            employment.Period.EndsOn,
            employment.Period.IsOpen);
}