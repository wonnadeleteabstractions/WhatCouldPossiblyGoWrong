using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterFacility;

/// <summary>
///     Handles <see cref="RegisterFacilityCommand"/> and publishes <see cref="FacilityRegisteredEvent"/>.
/// </summary>
public sealed class RegisterFacilityCommandHandler(
    IFacilityService facilityService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RegisterFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        RegisterFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await facilityService.RegisterAsync(
            request.Name,
            request.Type,
            request.LicenseNumber,
            request.Address,
            request.PhoneNumber,
            request.Email,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new FacilityRegisteredEvent(
                response.Id,
                response.Name,
                response.Type,
                response.RegisteredAt),
            cancellationToken);

        return response;
    }
}