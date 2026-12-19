using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RefuteDiagnosis;

/// <summary>
///     Handles <see cref="RefuteDiagnosisCommand"/>.
/// </summary>
public sealed class RefuteDiagnosisCommandHandler(
    IEncounterService encounterService) : ICommandHandler<RefuteDiagnosisCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        RefuteDiagnosisCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.RefuteDiagnosisAsync(
            request.EncounterId,
            request.DoctorId,
            request.DiagnosisId,
            cancellationToken);
    }
}