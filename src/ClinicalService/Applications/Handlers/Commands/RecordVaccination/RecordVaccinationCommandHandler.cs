using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVaccination;

/// <summary>
///     Handles <see cref="RecordVaccinationCommand"/> and publishes <see cref="VaccinationRecordedEvent"/>.
/// </summary>
public sealed class RecordVaccinationCommandHandler(
    IMedicalCardService medicalCardService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RecordVaccinationCommand, VaccinationResponse>
{
    /// <inheritdoc />
    public async Task<VaccinationResponse> Handle(
        RecordVaccinationCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await medicalCardService.RecordVaccinationAsync(
            request.PatientId,
            request.PerformerId,
            request.Vaccine,
            request.Dose,
            request.AdministeredAt,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new VaccinationRecordedEvent(
                request.PatientId,
                response.Id,
                response.Vaccine,
                response.Dose,
                response.AdministeredAt,
                response.CreatedAt),
            cancellationToken);

        return response;
    }
}