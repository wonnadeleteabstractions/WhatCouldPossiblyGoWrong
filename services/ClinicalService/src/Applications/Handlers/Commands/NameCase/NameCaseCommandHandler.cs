using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.NameCase;

/// <summary>
///     Handles <see cref="NameCaseCommand"/>.
/// </summary>
public sealed class NameCaseCommandHandler(
    IEncounterService encounterService) : ICommandHandler<NameCaseCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        NameCaseCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.NameCaseAsync(
            request.EncounterId,
            request.DoctorId,
            request.Value,
            cancellationToken);
    }
}