using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVitals;

/// <summary>
///     Command to record measured vital signs.
/// </summary>
public sealed record RecordVitalsCommand(
    Guid EncounterId,
    Guid DoctorId,
    string? Value) : ICommand<EncounterResponse>;