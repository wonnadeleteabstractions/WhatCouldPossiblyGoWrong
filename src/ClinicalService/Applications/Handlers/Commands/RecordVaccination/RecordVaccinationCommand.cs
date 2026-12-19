using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVaccination;

/// <summary>
///     Command to record an administered vaccination.
/// </summary>
public sealed record RecordVaccinationCommand(
    Guid PatientId,
    Guid PerformerId,
    string Vaccine,
    int Dose,
    DateTimeOffset AdministeredAt) : ICommand<VaccinationResponse>;