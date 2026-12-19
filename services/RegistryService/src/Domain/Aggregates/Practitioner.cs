using WhatCouldPossiblyGoWrong.RegistryService.Domain.Entities;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;

/// <summary>
///     Represents a practitioner aggregate.
/// </summary>
public sealed class Practitioner
{
    /// <summary>Unique identifier of the practitioner.</summary>
    public PractitionerId Id { get; }

    /// <summary>Identifier of the practitioner's user account in IdentityService.</summary>
    public UserId UserId { get; }

    /// <summary>First name.</summary>
    public FirstName FirstName { get; private set; }

    /// <summary>Last name.</summary>
    public LastName LastName { get; private set; }

    /// <summary>Profession of the practitioner.</summary>
    public Profession Profession { get; }

    /// <summary>Number of the professional license.</summary>
    public LicenseNumber LicenseNumber { get; private set; }

    private readonly List<Speciality> _specialities = [];

    /// <summary>Medical specialities; only doctors have them.</summary>
    public IReadOnlyCollection<Speciality> Specialities => _specialities.AsReadOnly();

    private readonly List<Employment> _employments = [];

    /// <summary>Current and past employments at facilities.</summary>
    public IReadOnlyCollection<Employment> Employments => _employments.AsReadOnly();

    /// <summary>Indicates whether the practitioner can currently work.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Date and time when the practitioner was added to the registry (UTC).</summary>
    public UtcTimestamp RegisteredAt { get; }

    /// <summary>Full name in the "Last First" order.</summary>
    public string FullName => $"{LastName} {FirstName}";

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Practitioner()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Practitioner(
        PractitionerId id,
        UserId userId,
        FirstName firstName,
        LastName lastName,
        Profession profession,
        LicenseNumber licenseNumber,
        UtcTimestamp registeredAt)
    {
        if (!Enum.IsDefined(profession))
        {
            throw new RegistryException("The specified profession is invalid.");
        }

        Id = id;
        UserId = userId;
        FirstName = firstName;
        LastName = lastName;
        Profession = profession;
        LicenseNumber = licenseNumber;
        RegisteredAt = registeredAt;
        IsActive = true;
    }

    /// <summary>
    ///     Adds a new active practitioner to the registry.
    /// </summary>
    public static Practitioner Register(
        Guid id,
        Guid userId,
        string firstName,
        string lastName,
        Profession profession,
        string licenseNumber,
        DateTimeOffset registeredAt)
    {
        return new Practitioner(
            PractitionerId.Of(id),
            UserId.Of(userId),
            FirstName.Of(firstName),
            LastName.Of(lastName),
            profession,
            LicenseNumber.Of(licenseNumber),
            UtcTimestamp.Of(registeredAt));
    }

    /// <summary>
    ///     Changes the practitioner's name, e.g. after marriage.
    /// </summary>
    public void Rename(string firstName, string lastName)
    {
        FirstName = FirstName.Of(firstName);
        LastName = LastName.Of(lastName);
    }

    /// <summary>
    ///     Replaces the professional license, e.g. after renewal.
    /// </summary>
    public void RenewLicense(string licenseNumber) =>
        LicenseNumber = LicenseNumber.Of(licenseNumber);

    /// <summary>
    ///     Adds a medical speciality. Only doctors can have specialities.
    /// </summary>
    public void AddSpeciality(string speciality)
    {
        if (Profession is not Profession.Doctor)
        {
            throw new RegistryException("Only doctors can have medical specialities.");
        }

        var value = Speciality.Of(speciality);

        if (HasSpeciality(value))
        {
            return;
        }

        _specialities.Add(value);
    }

    /// <summary>
    ///     Removes a medical speciality.
    /// </summary>
    public void RemoveSpeciality(string speciality)
    {
        var value = Speciality.Of(speciality);
        _specialities.RemoveAll(s => IsSame(s, value));
    }

    /// <summary>
    ///     Checks whether the practitioner has the specified speciality.
    /// </summary>
    public bool HasSpeciality(string speciality) => HasSpeciality(Speciality.Of(speciality));

    /// <summary>
    ///     Employs the practitioner at a facility.
    /// </summary>
    public Employment Employ(
        Guid employmentId,
        Facility facility,
        string jobTitle,
        DateOnly startsOn)
    {
        ArgumentNullException.ThrowIfNull(facility);

        if (!IsActive)
        {
            throw new RegistryException("An inactive practitioner cannot be employed.");
        }

        facility.EnsureCanEmploy(Profession);

        var period = EmploymentPeriod.Of(startsOn);

        if (_employments.Any(e => e.FacilityId == facility.Id && e.Period.Overlaps(period)))
        {
            throw new RegistryException("The practitioner is already employed at this facility for this period.");
        }

        var employment = Employment.Create(
            EmploymentId.Of(employmentId),
            facility.Id,
            JobTitle.Of(jobTitle),
            period);

        _employments.Add(employment);

        return employment;
    }

    /// <summary>
    ///     Changes the position held in an ongoing employment.
    /// </summary>
    public void ChangeJobTitle(Guid employmentId, string jobTitle) =>
        GetEmployment(employmentId).ChangeJobTitle(JobTitle.Of(jobTitle));

    /// <summary>
    ///     Ends an ongoing employment on the specified day.
    /// </summary>
    public void EndEmployment(Guid employmentId, DateOnly endsOn) =>
        GetEmployment(employmentId).End(endsOn);

    /// <summary>
    ///     Checks whether the practitioner works at the facility on the specified day.
    /// </summary>
    public bool IsEmployedAt(Guid facilityId, DateOnly date)
    {
        var id = FacilityId.Of(facilityId);

        return IsActive && _employments.Any(e => e.FacilityId == id && e.IsActiveOn(date));
    }

    /// <summary>
    ///     Throws if the practitioner does not work at the facility on the specified day.
    /// </summary>
    public void EnsureEmployedAt(Guid facilityId, DateOnly date)
    {
        if (!IsEmployedAt(facilityId, date))
        {
            throw new RegistryException("The practitioner is not employed at this facility.");
        }
    }

    /// <summary>
    ///     Deactivates the practitioner, e.g. on retirement or license revocation,
    ///     and ends all ongoing employments on the specified day.
    /// </summary>
    public void Deactivate(DateOnly endsOn)
    {
        if (!IsActive)
        {
            return;
        }

        foreach (var employment in _employments.Where(e => e.Period.IsOpen))
        {
            employment.End(endsOn);
        }

        IsActive = false;
    }

    /// <summary>
    ///     Allows a deactivated practitioner to work again. Employments must be added anew.
    /// </summary>
    public void Activate() => IsActive = true;

    private bool HasSpeciality(Speciality speciality) => _specialities.Any(s => IsSame(s, speciality));

    private static bool IsSame(Speciality left, Speciality right) =>
        string.Equals(left.Value, right.Value, StringComparison.OrdinalIgnoreCase);

    private Employment GetEmployment(Guid employmentId)
    {
        var id = EmploymentId.Of(employmentId);

        return _employments.SingleOrDefault(e => e.Id == id)
            ?? throw new RegistryException("The employment was not found for this practitioner.");
    }
}