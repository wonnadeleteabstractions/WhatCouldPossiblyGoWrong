using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkVaccinationAsEnteredInError;

/// <summary>
///     Command to mark a vaccination as recorded by mistake.
/// </summary>
public sealed record MarkVaccinationAsEnteredInErrorCommand(
    Guid PatientId,
    Guid PractitionerId,
    Guid VaccinationId) : ICommand;