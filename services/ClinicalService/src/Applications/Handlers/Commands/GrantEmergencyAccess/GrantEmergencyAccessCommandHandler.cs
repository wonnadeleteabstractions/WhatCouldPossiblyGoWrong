using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantEmergencyAccess;

/// <summary>
///     Handles <see cref="GrantEmergencyAccessCommand"/> and publishes <see cref="MedicalCardEmergencyAccessGrantedEvent"/>.
/// </summary>
public sealed class GrantEmergencyAccessCommandHandler(
    IMedicalCardService medicalCardService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<GrantEmergencyAccessCommand, AccessGrantResponse>
{
    /// <inheritdoc />
    public async Task<AccessGrantResponse> Handle(
        GrantEmergencyAccessCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await medicalCardService.GrantEmergencyAccessAsync(
            request.PatientId,
            request.DoctorId,
            request.Reason,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new MedicalCardEmergencyAccessGrantedEvent(
                request.PatientId,
                response.DoctorId,
                response.Id,
                request.Reason,
                response.ExpiresAt,
                response.GrantedAt),
            cancellationToken);

        return response;
    }
}