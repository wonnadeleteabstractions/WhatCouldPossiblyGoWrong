using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;

/// <summary>
///     Defines medical card operations.
/// </summary>
public interface IMedicalCardService
{
    /// <summary>
    ///     Opens a medical card for the patient. Returns the existing card if the patient already has one.
    /// </summary>
    Task<MedicalCardResponse> CreateAsync(
        Guid patientId,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves the patient's medical card for the patient or for a practitioner with active access.
    /// </summary>
    Task<MedicalCardResponse> GetAsync(
        Guid patientId,
        Guid requesterId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records the patient's blood type.
    /// </summary>
    Task SetBloodTypeAsync(
        Guid patientId,
        Guid doctorId,
        BloodType bloodType,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records an allergy.
    /// </summary>
    Task<AllergyResponse> RecordAllergyAsync(
        Guid patientId,
        Guid doctorId,
        string substance,
        string reaction,
        bool isCritical,
        DateTimeOffset recordedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Updates the reaction and criticality of an allergy.
    /// </summary>
    Task UpdateAllergyReactionAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        string reaction,
        bool isCritical,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks an allergy as resolved.
    /// </summary>
    Task ResolveAllergyAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks a resolved allergy as active again.
    /// </summary>
    Task ReactivateAllergyAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks an allergy as recorded by mistake.
    /// </summary>
    Task MarkAllergyAsEnteredInErrorAsync(
        Guid patientId,
        Guid doctorId,
        Guid allergyId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Records an administered vaccination.
    /// </summary>
    Task<VaccinationResponse> RecordVaccinationAsync(
        Guid patientId,
        Guid performerId,
        string vaccine,
        int dose,
        DateTimeOffset administeredAt,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks a vaccination as recorded by mistake.
    /// </summary>
    Task MarkVaccinationAsEnteredInErrorAsync(
        Guid patientId,
        Guid practitionerId,
        Guid vaccinationId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     The patient grants a doctor access to their card until the specified time.
    /// </summary>
    Task<AccessGrantResponse> GrantAccessAsync(
        Guid patientId,
        Guid doctorId,
        DateTimeOffset expiresAt,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     A doctor takes emergency access to a patient's card for a limited time.
    /// </summary>
    Task<AccessGrantResponse> GrantEmergencyAccessAsync(
        Guid patientId,
        Guid doctorId,
        string reason,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     The patient revokes an access grant.
    /// </summary>
    /// <returns>The revoked access grant.</returns>
    Task<AccessGrantResponse> RevokeAccessAsync(
        Guid patientId,
        Guid accessGrantId,
        DateTimeOffset now,
        CancellationToken cancellationToken);
}