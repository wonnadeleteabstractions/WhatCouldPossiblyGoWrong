using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a postal address of a facility.
/// </summary>
public sealed record Address : IValueObject
{
    public const int MaxRegionLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxStreetLength = 200;
    public const int MaxBuildingLength = 20;
    public const int MaxRoomLength = 20;
    public const int MinPostalCodeLength = 3;
    public const int MaxPostalCodeLength = 10;

    /// <summary>Region (oblast), e.g. 'Kyivska'.</summary>
    public string Region { get; }

    /// <summary>City or settlement.</summary>
    public string City { get; }

    /// <summary>Street name.</summary>
    public string Street { get; }

    /// <summary>Building number, e.g. '12' or '12A'.</summary>
    public string Building { get; }

    /// <summary>Optional office or room number within the building.</summary>
    public string? Room { get; }

    /// <summary>Postal code.</summary>
    public string PostalCode { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Address(
        string region,
        string city,
        string street,
        string building,
        string? room,
        string postalCode)
    {
        Region = region;
        City = city;
        Street = street;
        Building = building;
        Room = room;
        PostalCode = postalCode;
    }

    /// <summary>
    ///     Wraps the provided values into a Value Object.
    /// </summary>
    public static Address Of(
        string region,
        string city,
        string street,
        string building,
        string postalCode,
        string? room = null)
    {
        var normalizedPostalCode = Normalize(postalCode, "Postal code", MaxPostalCodeLength);

        if (normalizedPostalCode.Length < MinPostalCodeLength
            || !normalizedPostalCode.All(c => char.IsLetterOrDigit(c) || c is '-' or ' '))
        {
            throw new RegistryException("Postal code format is invalid.");
        }

        return new Address(
            Normalize(region, "Region", MaxRegionLength),
            Normalize(city, "City", MaxCityLength),
            Normalize(street, "Street", MaxStreetLength),
            Normalize(building, "Building", MaxBuildingLength),
            string.IsNullOrWhiteSpace(room) ? null : Normalize(room, "Room", MaxRoomLength),
            normalizedPostalCode);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        var building = Room is null ? Building : $"{Building}, {Room}";

        return $"{Street} {building}, {City}, {Region}, {PostalCode}";
    }

    private static string Normalize(string value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new RegistryException($"{name} cannot be empty.");
        }

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new RegistryException($"{name} cannot be longer than {maxLength} characters.");
        }

        if (normalized.Contains('\r') || normalized.Contains('\n'))
        {
            throw new RegistryException($"{name} cannot contain line breaks.");
        }

        return normalized;
    }
}