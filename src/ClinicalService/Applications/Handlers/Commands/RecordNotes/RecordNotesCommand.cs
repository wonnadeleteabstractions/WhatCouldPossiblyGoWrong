using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordNotes;

/// <summary>
///     Command to record the doctor's clinical notes.
/// </summary>
public sealed record RecordNotesCommand(
    Guid EncounterId,
    Guid DoctorId,
    string? Value) : ICommand<EncounterResponse>;