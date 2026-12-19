using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RefuteDiagnosis;

/// <summary>
///     Command to rule a diagnosis out.
/// </summary>
public sealed record RefuteDiagnosisCommand(
    Guid EncounterId,
    Guid DoctorId,
    Guid DiagnosisId) : ICommand<EncounterResponse>;