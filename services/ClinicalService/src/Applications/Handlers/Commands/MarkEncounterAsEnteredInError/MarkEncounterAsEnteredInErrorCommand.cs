using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkEncounterAsEnteredInError;

/// <summary>
///     Command to mark an encounter as created by mistake.
/// </summary>
public sealed record MarkEncounterAsEnteredInErrorCommand(
    Guid EncounterId,
    Guid DoctorId) : ICommand<EncounterResponse>;