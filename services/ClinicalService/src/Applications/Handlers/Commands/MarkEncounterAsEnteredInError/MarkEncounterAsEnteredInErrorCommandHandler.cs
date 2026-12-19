using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkEncounterAsEnteredInError;

/// <summary>
///     Handles <see cref="MarkEncounterAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkEncounterAsEnteredInErrorCommandHandler(
    IEncounterService encounterService) : ICommandHandler<MarkEncounterAsEnteredInErrorCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        MarkEncounterAsEnteredInErrorCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.MarkAsEnteredInErrorAsync(
            request.EncounterId,
            request.DoctorId,
            cancellationToken);
    }
}