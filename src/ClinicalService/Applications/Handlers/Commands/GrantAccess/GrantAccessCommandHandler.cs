using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantAccess;

/// <summary>
///     Handles <see cref="GrantAccessCommand"/> and publishes <see cref="MedicalCardAccessGrantedEvent"/>.
/// </summary>
public sealed class GrantAccessCommandHandler(
    IMedicalCardService medicalCardService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<GrantAccessCommand, AccessGrantResponse>
{
    /// <inheritdoc />
    public async Task<AccessGrantResponse> Handle(
        GrantAccessCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await medicalCardService.GrantAccessAsync(
            request.PatientId,
            request.DoctorId,
            request.ExpiresAt,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new MedicalCardAccessGrantedEvent(
                request.PatientId,
                response.DoctorId,
                response.Id,
                response.ExpiresAt,
                response.GrantedAt),
            cancellationToken);

        return response;
    }
}