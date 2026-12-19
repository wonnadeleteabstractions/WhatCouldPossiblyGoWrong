using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;

/// <summary>
///     Represents a facility aggregate.
/// </summary>
public sealed class Facility
{
    /// <summary>Unique identifier of the facility.</summary>
    public FacilityId Id { get; }

    /// <summary>Official name of the facility.</summary>
    public FacilityName Name { get; private set; }

    /// <summary>Kind of the facility.</summary>
    public FacilityType Type { get; }

    /// <summary>Number of the license the facility operates under.</summary>
    public LicenseNumber LicenseNumber { get; private set; }

    /// <summary>Postal address of the facility.</summary>
    public Address Address { get; private set; }

    /// <summary>Contact phone number.</summary>
    public PhoneNumber PhoneNumber { get; private set; }

    /// <summary>Optional contact email.</summary>
    public Email? Email { get; private set; }

    /// <summary>Current operating status.</summary>
    public FacilityStatus Status { get; private set; }

    /// <summary>Date and time when the facility was added to the registry (UTC).</summary>
    public UtcTimestamp RegisteredAt { get; }

    /// <summary>Date and time when the facility was permanently closed (UTC).</summary>
    public UtcTimestamp? ClosedAt { get; private set; }

    /// <summary>Indicates whether the facility is currently operating.</summary>
    public bool IsOperating => Status is FacilityStatus.Active;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Facility()
    {
        Address = null!;
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Facility(
        FacilityId id,
        FacilityName name,
        FacilityType type,
        LicenseNumber licenseNumber,
        Address address,
        PhoneNumber phoneNumber,
        Email? email,
        UtcTimestamp registeredAt)
    {
        if (!Enum.IsDefined(type))
        {
            throw new RegistryException("The specified facility type is invalid.");
        }

        Id = id;
        Name = name;
        Type = type;
        LicenseNumber = licenseNumber;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
        RegisteredAt = registeredAt;
        Status = FacilityStatus.Active;
    }

    /// <summary>
    ///     Adds a new operating facility to the registry.
    /// </summary>
    public static Facility Register(
        Guid id,
        string name,
        FacilityType type,
        string licenseNumber,
        Address address,
        string phoneNumber,
        DateTimeOffset registeredAt,
        string? email = null)
    {
        ArgumentNullException.ThrowIfNull(address);

        return new Facility(
            FacilityId.Of(id),
            FacilityName.Of(name),
            type,
            LicenseNumber.Of(licenseNumber),
            address,
            PhoneNumber.Of(phoneNumber),
            email is not null ? ValueObjects.Email.Of(email) : null,
            UtcTimestamp.Of(registeredAt));
    }

    /// <summary>
    ///     Changes the official name of the facility.
    /// </summary>
    public void Rename(string name)
    {
        EnsureNotClosed();

        Name = FacilityName.Of(name);
    }

    /// <summary>
    ///     Moves the facility to a new address.
    /// </summary>
    public void Relocate(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);
        EnsureNotClosed();

        Address = address;
    }

    /// <summary>
    ///     Updates the contact details of the facility.
    /// </summary>
    public void ChangeContacts(string phoneNumber, string? email)
    {
        EnsureNotClosed();

        PhoneNumber = PhoneNumber.Of(phoneNumber);
        Email = email is not null ? ValueObjects.Email.Of(email) : null;
    }

    /// <summary>
    ///     Replaces the license the facility operates under, e.g. after renewal.
    /// </summary>
    public void RenewLicense(string licenseNumber)
    {
        EnsureNotClosed();

        LicenseNumber = LicenseNumber.Of(licenseNumber);
    }

    /// <summary>
    ///     Temporarily stops the facility from operating.
    /// </summary>
    public void Suspend()
    {
        EnsureNotClosed();
        Status = FacilityStatus.Suspended;
    }

    /// <summary>
    ///     Resumes operation of a suspended facility.
    /// </summary>
    public void Resume()
    {
        EnsureNotClosed();
        Status = FacilityStatus.Active;
    }

    /// <summary>
    ///     Permanently closes the facility.
    /// </summary>
    public void Close(DateTimeOffset closedAt)
    {
        if (Status is FacilityStatus.Closed)
        {
            return;
        }

        var timestamp = UtcTimestamp.Of(closedAt);

        if (timestamp < RegisteredAt)
        {
            throw new RegistryException(
                "The closing time cannot be earlier than the time the facility was registered.");
        }

        ClosedAt = timestamp;
        Status = FacilityStatus.Closed;
    }

    /// <summary>
    ///     Throws if a practitioner of the specified profession cannot be employed here.
    /// </summary>
    public void EnsureCanEmploy(Profession profession)
    {
        if (!IsOperating)
        {
            throw new RegistryException(
                $"This facility is {Status.ToString().ToLowerInvariant()} and cannot employ practitioners.");
        }

        var isPharmacy = Type is FacilityType.Pharmacy;

        if (profession is Profession.Pharmacist && !isPharmacy)
        {
            throw new RegistryException("Pharmacists can be employed only at pharmacies.");
        }

        if (profession is not Profession.Pharmacist && isPharmacy)
        {
            throw new RegistryException("Only pharmacists can be employed at pharmacies.");
        }
    }

    private void EnsureNotClosed()
    {
        if (Status is FacilityStatus.Closed)
        {
            throw new RegistryException("This facility has been closed and can no longer be changed.");
        }
    }
}