using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkDiagnosisAsPrimary;

/// <summary>
///     Handles <see cref="MarkDiagnosisAsPrimaryCommand"/>.
/// </summary>
public sealed class MarkDiagnosisAsPrimaryCommandHandler(
    IEncounterService encounterService) : ICommandHandler<MarkDiagnosisAsPrimaryCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        MarkDiagnosisAsPrimaryCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.MarkDiagnosisAsPrimaryAsync(
            request.EncounterId,
            request.DoctorId,
            request.DiagnosisId,
            cancellationToken);
    }
}