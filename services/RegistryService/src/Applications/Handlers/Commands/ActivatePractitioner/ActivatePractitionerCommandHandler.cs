using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ActivatePractitioner;

/// <summary>
///     Handles <see cref="ActivatePractitionerCommand"/> and publishes <see cref="PractitionerActivatedEvent"/>.
/// </summary>
public sealed class ActivatePractitionerCommandHandler(
    IPractitionerService practitionerService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<ActivatePractitionerCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        ActivatePractitionerCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.ActivateAsync(
            request.PractitionerId,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new PractitionerActivatedEvent(
                response.Id,
                response.UserId,
                response.Profession,
                timeProvider.GetUtcNow()),
            cancellationToken);

        return response;
    }
}