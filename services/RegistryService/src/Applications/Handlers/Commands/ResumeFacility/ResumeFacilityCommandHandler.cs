using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ResumeFacility;

/// <summary>
///     Handles <see cref="ResumeFacilityCommand"/> and publishes <see cref="FacilityStatusChangedEvent"/>.
/// </summary>
public sealed class ResumeFacilityCommandHandler(
    IFacilityService facilityService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<ResumeFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        ResumeFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await facilityService.ResumeAsync(
            request.FacilityId,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new FacilityStatusChangedEvent(
                response.Id,
                response.Status,
                now),
            cancellationToken);

        return response;
    }
}