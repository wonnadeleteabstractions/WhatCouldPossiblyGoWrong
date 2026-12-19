using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ReactivateAllergy;

/// <summary>
///     Command to mark a resolved allergy as active again.
/// </summary>
public sealed record ReactivateAllergyCommand(
    Guid PatientId,
    Guid DoctorId,
    Guid AllergyId) : ICommand;