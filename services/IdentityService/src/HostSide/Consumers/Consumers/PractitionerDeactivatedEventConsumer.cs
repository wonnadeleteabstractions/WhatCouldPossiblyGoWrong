using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RevokePractitionerRole;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.Consumers;

/// <summary>
///     Turns a deactivated practitioner back into a patient.
/// </summary>
public sealed class PractitionerDeactivatedEventConsumer(
    ISender sender) : IEventConsumer<PractitionerDeactivatedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<PractitionerDeactivatedEvent> context)
    {
        await sender.Send(
            new RevokePractitionerRoleCommand(context.Message.UserId),
            context.CancellationToken);
    }
}