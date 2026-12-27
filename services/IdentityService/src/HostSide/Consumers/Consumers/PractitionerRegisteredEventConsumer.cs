using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.AssignPractitionerRole;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.Consumers.Consumers;

/// <summary>
///     Gives a newly registered practitioner the role of their profession, so their next token carries it.
/// </summary>
public sealed class PractitionerRegisteredEventConsumer(
    ISender sender) : IEventConsumer<PractitionerRegisteredEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<PractitionerRegisteredEvent> context)
    {
        await sender.Send(
            new AssignPractitionerRoleCommand(
                context.Message.UserId,
                Enum.Parse<UserRole>(context.Message.Profession)),
            context.CancellationToken);
    }
}