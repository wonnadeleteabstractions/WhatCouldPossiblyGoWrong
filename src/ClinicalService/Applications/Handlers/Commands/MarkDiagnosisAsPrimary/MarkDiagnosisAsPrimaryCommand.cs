using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkDiagnosisAsPrimary;

/// <summary>
///     Command to make a diagnosis the main diagnosis of an encounter.
/// </summary>
public sealed record MarkDiagnosisAsPrimaryCommand(
    Guid EncounterId,
    Guid DoctorId,
    Guid DiagnosisId) : ICommand<EncounterResponse>;