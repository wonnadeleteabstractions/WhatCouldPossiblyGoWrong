using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EndEmployment;

/// <summary>
///     Handles <see cref="EndEmploymentCommand"/> and publishes <see cref="EmploymentEndedEvent"/>.
/// </summary>
public sealed class EndEmploymentCommandHandler(
    IPractitionerService practitionerService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<EndEmploymentCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        EndEmploymentCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await practitionerService.EndEmploymentAsync(
            request.PractitionerId,
            request.EmploymentId,
            request.EndsOn,
            cancellationToken);

        var employment = response.Employments.Single(e => e.Id == request.EmploymentId);

        await eventPublisher.PublishAsync(
            new EmploymentEndedEvent(
                response.Id,
                response.UserId,
                employment.FacilityId,
                request.EmploymentId,
                request.EndsOn,
                now),
            cancellationToken);

        return response;
    }
}