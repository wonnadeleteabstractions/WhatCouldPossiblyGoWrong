using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordAllergy;

/// <summary>
///     Handles <see cref="RecordAllergyCommand"/> and publishes <see cref="AllergyRecordedEvent"/>.
/// </summary>
public sealed class RecordAllergyCommandHandler(
    IMedicalCardService medicalCardService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RecordAllergyCommand, AllergyResponse>
{
    /// <inheritdoc />
    public async Task<AllergyResponse> Handle(
        RecordAllergyCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await medicalCardService.RecordAllergyAsync(
            request.PatientId,
            request.DoctorId,
            request.Substance,
            request.Reaction,
            request.IsCritical,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new AllergyRecordedEvent(
                request.PatientId,
                response.Id,
                response.Substance,
                response.Reaction,
                response.IsCritical,
                response.RecordedAt),
            cancellationToken);

        return response;
    }
}