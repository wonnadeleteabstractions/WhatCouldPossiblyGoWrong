using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.NameCase;

/// <summary>
///     Command to name the clinical case of an encounter.
/// </summary>
public sealed record NameCaseCommand(
    Guid EncounterId,
    Guid DoctorId,
    string? Value) : ICommand<EncounterResponse>;