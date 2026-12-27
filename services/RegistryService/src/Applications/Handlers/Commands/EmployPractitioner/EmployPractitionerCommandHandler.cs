using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EmployPractitioner;

/// <summary>
///     Handles <see cref="EmployPractitionerCommand"/> and publishes <see cref="PractitionerEmployedEvent"/>.
/// </summary>
public sealed class EmployPractitionerCommandHandler(
    IPractitionerService practitionerService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<EmployPractitionerCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        EmployPractitionerCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var employmentId = Guid.CreateVersion7();

        var response = await practitionerService.EmployAsync(
            request.PractitionerId,
            employmentId,
            request.FacilityId,
            request.JobTitle,
            request.StartsOn,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new PractitionerEmployedEvent(
                response.Id,
                response.UserId,
                request.FacilityId,
                employmentId,
                request.StartsOn,
                now),
            cancellationToken);

        return response;
    }
}