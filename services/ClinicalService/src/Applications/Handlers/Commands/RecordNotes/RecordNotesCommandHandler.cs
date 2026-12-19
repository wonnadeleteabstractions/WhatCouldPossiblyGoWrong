using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordNotes;

/// <summary>
///     Handles <see cref="RecordNotesCommand"/>.
/// </summary>
public sealed class RecordNotesCommandHandler(
    IEncounterService encounterService) : ICommandHandler<RecordNotesCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        RecordNotesCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.RecordNotesAsync(
            request.EncounterId,
            request.DoctorId,
            request.Value,
            cancellationToken);
    }
}