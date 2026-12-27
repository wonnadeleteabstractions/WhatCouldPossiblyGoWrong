using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.CloseFacility;

/// <summary>
///     Handles <see cref="CloseFacilityCommand"/> and publishes <see cref="FacilityStatusChangedEvent"/>.
/// </summary>
public sealed class CloseFacilityCommandHandler(
    IFacilityService facilityService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<CloseFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        CloseFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await facilityService.CloseAsync(
            request.FacilityId,
            now,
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