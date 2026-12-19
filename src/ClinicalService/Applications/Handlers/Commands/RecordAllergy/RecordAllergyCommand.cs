using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordAllergy;

/// <summary>
///     Command to record an allergy.
/// </summary>
public sealed record RecordAllergyCommand(
    Guid PatientId,
    Guid DoctorId,
    string Substance,
    string Reaction,
    bool IsCritical) : ICommand<AllergyResponse>;