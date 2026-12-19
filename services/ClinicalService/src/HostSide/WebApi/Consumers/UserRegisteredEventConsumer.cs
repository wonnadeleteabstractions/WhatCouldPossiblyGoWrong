using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CreateMedicalCard;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Consumers;

/// <summary>
///     Opens a medical card for every newly registered user (all new accounts get the Patient role).
/// </summary>
/// <remarks>
///     Opening a card is idempotent, so a redelivered event does not create a second card.
/// </remarks>
public sealed class UserRegisteredEventConsumer(
    ISender sender) : IEventConsumer<UserRegisteredEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        await sender.Send(
            new CreateMedicalCardCommand(context.Message.UserId),
            context.CancellationToken);
    }
}