using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.DeactivatePractitioner;

/// <summary>
///     Handles <see cref="DeactivatePractitionerCommand"/> and publishes <see cref="PractitionerDeactivatedEvent"/>.
/// </summary>
public sealed class DeactivatePractitionerCommandHandler(
    IPractitionerService practitionerService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<DeactivatePractitionerCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        DeactivatePractitionerCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var endsOn = request.EndsOn ?? DateOnly.FromDateTime(now.UtcDateTime);

        var response = await practitionerService.DeactivateAsync(
            request.PractitionerId,
            endsOn,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new PractitionerDeactivatedEvent(
                response.Id,
                response.UserId,
                endsOn,
                now),
            cancellationToken);

        return response;
    }
}