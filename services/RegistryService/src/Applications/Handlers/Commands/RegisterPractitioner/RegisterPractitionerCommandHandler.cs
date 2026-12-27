using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterPractitioner;

/// <summary>
///     Handles <see cref="RegisterPractitionerCommand"/> and publishes <see cref="PractitionerRegisteredEvent"/>.
/// </summary>
public sealed class RegisterPractitionerCommandHandler(
    IPractitionerService practitionerService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RegisterPractitionerCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        RegisterPractitionerCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await practitionerService.RegisterAsync(
            request.UserId,
            request.FirstName,
            request.LastName,
            request.Profession,
            request.LicenseNumber,
            request.Specialities,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new PractitionerRegisteredEvent(
                response.Id,
                response.UserId,
                response.Profession,
                response.RegisteredAt),
            cancellationToken);

        return response;
    }
}