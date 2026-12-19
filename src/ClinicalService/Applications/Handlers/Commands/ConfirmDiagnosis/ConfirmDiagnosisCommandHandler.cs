using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ConfirmDiagnosis;

/// <summary>
///     Handles <see cref="ConfirmDiagnosisCommand"/>.
/// </summary>
public sealed class ConfirmDiagnosisCommandHandler(
    IEncounterService encounterService) : ICommandHandler<ConfirmDiagnosisCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        ConfirmDiagnosisCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.ConfirmDiagnosisAsync(
            request.EncounterId,
            request.DoctorId,
            request.DiagnosisId,
            cancellationToken);
    }
}