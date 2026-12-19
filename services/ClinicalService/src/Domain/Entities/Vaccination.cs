using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;

/// <summary>
///     Represents a vaccination recorded in a patient's medical card.
/// </summary>
public sealed class Vaccination
{
    /// <summary>Unique identifier of the vaccination record.</summary>
    public VaccinationId Id { get; }

    /// <summary>Name of the administered vaccine.</summary>
    public VaccineName Vaccine { get; }

    /// <summary>Ordinal number of the dose within the vaccination series.</summary>
    public VaccineDose Dose { get; }

    /// <summary>Identifier of the medical staff member who administered the vaccine.</summary>
    public PerformerId PerformerId { get; }

    /// <summary>Date and time when the vaccine was administered (UTC).</summary>
    public UtcTimestamp AdministeredAt { get; }

    /// <summary>Indicates whether the record was created by mistake and must be ignored.</summary>
    public bool IsEnteredInError { get; private set; }

    /// <summary>Date and time when the record was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Vaccination()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Vaccination(
        VaccinationId id,
        VaccineName vaccine,
        VaccineDose dose,
        PerformerId performerId,
        UtcTimestamp administeredAt,
        UtcTimestamp createdAt)
    {
        Id = id;
        Vaccine = vaccine;
        Dose = dose;
        PerformerId = performerId;
        AdministeredAt = administeredAt;
        CreatedAt = createdAt;
        IsEnteredInError = false;
    }

    /// <summary>
    ///     Creates a new vaccination record.
    /// </summary>
    public static Vaccination Create(
        VaccinationId id,
        VaccineName vaccine,
        VaccineDose dose,
        PerformerId performerId,
        UtcTimestamp administeredAt,
        UtcTimestamp createdAt) =>
        new(id, vaccine, dose, performerId, administeredAt, createdAt);

    /// <summary>
    ///     Checks whether this record documents the same dose of the same vaccine.
    /// </summary>
    public bool IsSameDoseAs(VaccineName vaccine, VaccineDose dose) =>
        !IsEnteredInError
        && Dose == dose
        && string.Equals(Vaccine.Value, vaccine.Value, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    ///     Marks the record as created by mistake.
    /// </summary>
    public void MarkAsEnteredInError() => IsEnteredInError = true;
}