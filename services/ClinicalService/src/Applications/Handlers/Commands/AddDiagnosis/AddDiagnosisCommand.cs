using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.AddDiagnosis;

/// <summary>
///     Command to establish a diagnosis in an encounter.
/// </summary>
public sealed record AddDiagnosisCommand(
    Guid EncounterId,
    Guid DoctorId,
    string Icd10Code,
    string Name,
    string Certainty,
    bool IsPrimary) : ICommand<DiagnosisResponse>;