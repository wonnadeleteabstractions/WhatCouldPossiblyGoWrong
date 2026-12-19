using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.FinishEncounter;

/// <summary>
///     Handles <see cref="FinishEncounterCommand"/> and publishes <see cref="EncounterFinishedEvent"/>.
/// </summary>
public sealed class FinishEncounterCommandHandler(
    IEncounterService encounterService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<FinishEncounterCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        FinishEncounterCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await encounterService.FinishAsync(
            request.EncounterId,
            request.DoctorId,
            now,
            cancellationToken);

        var primaryDiagnosis = response.Diagnoses.FirstOrDefault(d => d.IsPrimary);

        await eventPublisher.PublishAsync(
            new EncounterFinishedEvent(
                response.PatientId,
                response.Id,
                response.CaseName,
                primaryDiagnosis?.Icd10Code,
                primaryDiagnosis?.Name,
                response.FinishedAt ?? now),
            cancellationToken);

        return response;
    }
}