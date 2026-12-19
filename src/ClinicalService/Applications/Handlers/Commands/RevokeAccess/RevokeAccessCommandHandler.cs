using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RevokeAccess;

/// <summary>
///     Handles <see cref="RevokeAccessCommand"/> and publishes <see cref="MedicalCardAccessRevokedEvent"/>.
/// </summary>
public sealed class RevokeAccessCommandHandler(
    IMedicalCardService medicalCardService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RevokeAccessCommand, AccessGrantResponse>
{
    /// <inheritdoc />
    public async Task<AccessGrantResponse> Handle(
        RevokeAccessCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await medicalCardService.RevokeAccessAsync(
            request.PatientId,
            request.AccessGrantId,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new MedicalCardAccessRevokedEvent(
                request.PatientId,
                response.DoctorId,
                response.Id,
                now),
            cancellationToken);

        return response;
    }
}