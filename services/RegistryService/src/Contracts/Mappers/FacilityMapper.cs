using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Mappers;

/// <summary>
///     Maps facilities to their response representation.
/// </summary>
public static class FacilityMapper
{
    /// <summary>
    ///     Maps a facility to its response representation.
    /// </summary>
    public static FacilityResponse ToResponse(this Facility facility) =>
        new(
            facility.Id.Value,
            facility.Name.Value,
            facility.Type.ToString(),
            facility.LicenseNumber.Value,
            facility.Address.ToResponse(),
            facility.PhoneNumber.Value,
            facility.Email?.Value,
            facility.Status.ToString(),
            facility.IsOperating,
            facility.RegisteredAt.Value,
            facility.ClosedAt?.Value);

    /// <summary>
    ///     Maps an address to its response representation.
    /// </summary>
    public static AddressResponse ToResponse(this Address address) =>
        new(
            address.Region,
            address.City,
            address.Street,
            address.Building,
            address.Room,
            address.PostalCode,
            address.ToString());
}