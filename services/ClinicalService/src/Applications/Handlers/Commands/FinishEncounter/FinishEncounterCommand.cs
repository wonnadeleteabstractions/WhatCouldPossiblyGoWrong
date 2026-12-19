using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.FinishEncounter;

/// <summary>
///     Command to finish an encounter.
/// </summary>
public sealed record FinishEncounterCommand(
    Guid EncounterId,
    Guid DoctorId) : ICommand<EncounterResponse>;