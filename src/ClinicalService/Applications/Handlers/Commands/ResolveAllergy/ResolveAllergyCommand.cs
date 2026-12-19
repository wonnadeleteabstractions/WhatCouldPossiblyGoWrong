using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ResolveAllergy;

/// <summary>
///     Command to mark an allergy as resolved.
/// </summary>
public sealed record ResolveAllergyCommand(
    Guid PatientId,
    Guid DoctorId,
    Guid AllergyId) : ICommand;