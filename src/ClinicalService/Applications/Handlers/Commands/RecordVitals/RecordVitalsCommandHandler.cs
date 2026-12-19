using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVitals;

/// <summary>
///     Handles <see cref="RecordVitalsCommand"/>.
/// </summary>
public sealed class RecordVitalsCommandHandler(
    IEncounterService encounterService) : ICommandHandler<RecordVitalsCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        RecordVitalsCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.RecordVitalsAsync(
            request.EncounterId,
            request.DoctorId,
            request.Value,
            cancellationToken);
    }
}