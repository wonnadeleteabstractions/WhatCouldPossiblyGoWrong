using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.UpdateAllergyReaction;

/// <summary>
///     Command to update the reaction and criticality of an allergy.
/// </summary>
public sealed record UpdateAllergyReactionCommand(
    Guid PatientId,
    Guid DoctorId,
    Guid AllergyId,
    string Reaction,
    bool IsCritical) : ICommand;