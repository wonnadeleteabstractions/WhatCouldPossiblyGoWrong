using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.SuspendFacility;

/// <summary>
///     Handles <see cref="SuspendFacilityCommand"/> and publishes <see cref="FacilityStatusChangedEvent"/>.
/// </summary>
public sealed class SuspendFacilityCommandHandler(
    IFacilityService facilityService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<SuspendFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        SuspendFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await facilityService.SuspendAsync(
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