using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.AssignPractitionerRole;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.Consumers;

/// <summary>
///     Gives a reactivated practitioner the role of their profession back.
/// </summary>
public sealed class PractitionerActivatedEventConsumer(
    ISender sender) : IEventConsumer<PractitionerActivatedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<PractitionerActivatedEvent> context)
    {
        await sender.Send(
            new AssignPractitionerRoleCommand(
                context.Message.UserId,
                Enum.Parse<UserRole>(context.Message.Profession)),
            context.CancellationToken);
    }
}