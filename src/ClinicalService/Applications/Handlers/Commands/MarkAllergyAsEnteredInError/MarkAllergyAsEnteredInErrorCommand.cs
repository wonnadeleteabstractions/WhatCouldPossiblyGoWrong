using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkAllergyAsEnteredInError;

/// <summary>
///     Command to mark an allergy as recorded by mistake.
/// </summary>
public sealed record MarkAllergyAsEnteredInErrorCommand(
    Guid PatientId,
    Guid DoctorId,
    Guid AllergyId) : ICommand;