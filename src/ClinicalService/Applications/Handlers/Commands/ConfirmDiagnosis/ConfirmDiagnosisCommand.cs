using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ConfirmDiagnosis;

/// <summary>
///     Command to confirm a provisional diagnosis.
/// </summary>
public sealed record ConfirmDiagnosisCommand(
    Guid EncounterId,
    Guid DoctorId,
    Guid DiagnosisId) : ICommand<EncounterResponse>;