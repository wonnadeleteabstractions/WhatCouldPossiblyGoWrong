using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.AddDiagnosis;

/// <summary>
///     Handles <see cref="AddDiagnosisCommand"/>.
/// </summary>
public sealed class AddDiagnosisCommandHandler(
    IEncounterService encounterService,
    TimeProvider timeProvider) : ICommandHandler<AddDiagnosisCommand, DiagnosisResponse>
{
    /// <inheritdoc />
    public async Task<DiagnosisResponse> Handle(
        AddDiagnosisCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.AddDiagnosisAsync(
            request.EncounterId,
            request.DoctorId,
            request.Icd10Code,
            request.Name,
            Enum.Parse<DiagnosisCertainty>(request.Certainty, ignoreCase: true),
            request.IsPrimary,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}